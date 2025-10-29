using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using ProjectManagmentSystem.Controllers.DTO;
using ProjectManagmentSystem.Controllers.personDTO;
using ProjectManagmentSystem.Controllers.Services.Inteface;
using ProjectManagmentSystem.Controllers.TokenService.accessToken;
using ProjectManagmentSystem.Migrations;
using ProjectManagmentSystem.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using static ProjectManagmentSystem.Controllers.DTO.AdminDto;

namespace ProjectManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly ProjectManagmentSystemContext _projectManagmentSystemContext;


        private readonly TokenServiceInterface _tokenServiceInterface;



        public PersonController(ProjectManagmentSystemContext _projectManagmentSystemContext, TokenServiceInterface tokenServiceInterface)
        {
            this._projectManagmentSystemContext = _projectManagmentSystemContext;


            _tokenServiceInterface = tokenServiceInterface;
        }

        [HttpPost]

        public async Task<ActionResult> Signup([FromBody] SignUpDTO signUpDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    var newPerson = new Employee
                    {
                        Id = Guid.NewGuid(),
                        E_Name = signUpDTO.E_Name,
                        Surname = signUpDTO.Surname,
                        E_Password = signUpDTO.E_Password
                    };

                    await _projectManagmentSystemContext.Employees.AddAsync(newPerson);
                    await _projectManagmentSystemContext.SaveChangesAsync();
                    return Ok(signUpDTO);

                }
                return BadRequest();

            }

            catch (Exception e)
            {

                return BadRequest("სახელი გვარი ან პაროლი არ აკმაყოფილებს მოთხოვნებს");

            }

        }


        [Route("authorzation")]

        [HttpPost]

        public async Task<ActionResult> Authorization(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var login = await _projectManagmentSystemContext.Employees.FirstOrDefaultAsync(item => item.E_Name == loginDto.E_Name && item.E_Password == loginDto.E_Password);
            if (login == null)
            {
                return BadRequest("momxmarebeli ar arsebobs");
            }

            var roleName = await _projectManagmentSystemContext.RoleForEachPerson.Include(x => x.Role)
                .Where(rp => rp.Employee_Id == login.Id)
                 .Select(rp => rp.Role.RoleName)
                .FirstOrDefaultAsync();

            Console.WriteLine(roleName);
            var accessToken = _tokenServiceInterface.GenerateToken(new InfoDTO {Id= login.Id, Role = roleName });
            var refreshTokenn = _tokenServiceInterface.GenerateRefreshToken(login);
            

            return Ok(new
            {
                accessToken,
                refreshToken = refreshTokenn.Result?.Token,
                
            });


        }




        [Authorize]
        [Route("addProject")]

        [HttpPost]

        public async Task<ActionResult> CreateProject([FromBody] AdminDto dto)
        {

           if (!ModelState.IsValid) return BadRequest(ModelState);


            var roleName = User.FindFirstValue("Role");
             

            var UserId = User.FindFirstValue("UserId");

            if (roleName != "Admin")
            {
                return Unauthorized();
            }

            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"{claim.Type}: {claim.Value}");
            }

            var project = new Project
            {
                Id = Guid.NewGuid(),
                ProjectName = dto.ProjectName,
                Description = dto.Description,
                CreatedDate = DateTime.Now,
                CreatedBy = Guid.Parse(UserId)
            };


            await _projectManagmentSystemContext.Projects.AddAsync(project);
            await _projectManagmentSystemContext.SaveChangesAsync();
            return Ok("dsa");
        }


        [HttpPut("projects/{id:guid}")]
        [Authorize]
        public async Task<ActionResult> UpdateProject(Guid id, [FromBody] AdminDto dto)
        {
            if (dto == null)
            {
                return BadRequest("მონაცემები არასწორია");
            }


            var roleName = User.FindFirstValue("Role");


            var UserId = User.FindFirstValue("UserId");

            if (roleName != "Admin")
            {
                return Unauthorized();
            }

            var project = await _projectManagmentSystemContext.Projects.FindAsync(id);
            if (project == null) return NotFound("პროექტი არ არსებობს");

            
           

            project.ProjectName = dto.ProjectName;
            project.Description = dto.Description;
            await _projectManagmentSystemContext.SaveChangesAsync();
            return Ok(project);
        }


        
        [HttpDelete("project/{id:guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            var roleName = User.FindFirstValue("Role");
            var userId = User.FindFirstValue("UserId");

            // 1️⃣ Find the project by ID
            var project = await _projectManagmentSystemContext.Projects.FindAsync(id);
            if (project == null)
                return NotFound("Project not found.");

            // 2️⃣ Check if project is referenced in ProjectForEachPerson table
            var relatedEntries = _projectManagmentSystemContext.ProjectForEachPerson
                .Where(p => p.ProjectId == id)
                .ToList();

            var related2 = _projectManagmentSystemContext.TasksForProjects
               .Where(p => p.ProjectId == id)
               .ToList();


            // 3️⃣ If found, remove all related records first
            if (relatedEntries.Any())
            {
                _projectManagmentSystemContext.ProjectForEachPerson.RemoveRange(relatedEntries);
            }

            if (related2.Any())
            {
                _projectManagmentSystemContext.TasksForProjects.RemoveRange(related2);
            }

            // 4️⃣ Now remove the main project
            _projectManagmentSystemContext.Projects.Remove(project);

            // 5️⃣ Save all changes together
            await _projectManagmentSystemContext.SaveChangesAsync();

            return NoContent();
        }





       



        [HttpPost("AddTask")]
        [Authorize]
        public async Task<IActionResult> AddTasks(tDTO dto)
        {
            
            var roleName = User.FindFirstValue("Role");
            var userId = User.FindFirstValue("UserId");

           
            var task = new ProjectManagmentSystem.Models.Task
            {
              
                TaskName = dto.TaskName
            };

            
            await  _projectManagmentSystemContext.Tasks.AddAsync(task);
            await _projectManagmentSystemContext.SaveChangesAsync();

            return Ok(new { message = "დავალება წარმატებით დაემატა" });
        }


        [Authorize]
        [HttpDelete("DeleteTask/{id:guid}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var roleName = User.FindFirstValue("Role");
            var userId = User.FindFirstValue("UserId");


            var task = await _projectManagmentSystemContext.Tasks
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();

            if (task == null)
            {
                return NotFound("Დავალება ვერ მოიძებნა ან უკვე წაშლილია");
            }

            
            var assignedEmployees = _projectManagmentSystemContext.EmployeesAsignedToTasks
                .Where(e => e.TaskId == id)
                .ToList();

            var tasksForProjects = _projectManagmentSystemContext.TasksForProjects
                .Where(t => t.Id == id)
                .ToList();

         
            if (assignedEmployees.Any())
                _projectManagmentSystemContext.EmployeesAsignedToTasks.RemoveRange(assignedEmployees);

            if (tasksForProjects.Any())
                _projectManagmentSystemContext.TasksForProjects.RemoveRange(tasksForProjects);

          
            _projectManagmentSystemContext.Tasks.Remove(task);

          
            await _projectManagmentSystemContext.SaveChangesAsync();

            return Ok(new { message = "Დავალება წარმატებით წაიშალა." });
        }





        [Authorize]
        [HttpPut("UpdateTask")]
        public async Task<IActionResult> UpdateTasks(TaskUpdateDto dto)
        {
            var roleName = User.FindFirstValue("Role");
            var userId = User.FindFirstValue("UserId");

            var filtered = await _projectManagmentSystemContext.Tasks.FindAsync(dto.Id);

            if (filtered == null)
            {
                return BadRequest("დავალება ვერ მოიძებნა");
            }

            filtered.TaskName = dto.TaskName;

            await _projectManagmentSystemContext.SaveChangesAsync();

            return Ok(new { message = "დავალება წარმატებით განახლდა" });
        }




        [Authorize]
        [HttpPost("assign-project")]
        public async Task<IActionResult> AssignProjectToEmployee([FromBody] assignPDTO assignPDTO)
        {
            
            Guid pId = Guid.Parse(assignPDTO.ProjectId);
            Guid eId = Guid.Parse(assignPDTO.EmployeeId);

            var project = await _projectManagmentSystemContext.Projects.FindAsync(pId);
            var employee = await _projectManagmentSystemContext.Employees.FindAsync(eId);

            if (project == null || employee == null)

                return NotFound("პროექტი ან თანამშრომელი არ მოიძებნა");

            Console.WriteLine(project);
            Console.WriteLine(employee);

          
             
            var ProjectForEmployee = new ProjectForEachPerson
            {
                
                ProjectId = pId,
                EmployeeId = eId
            };

            await _projectManagmentSystemContext.ProjectForEachPerson.AddAsync(ProjectForEmployee);
            await _projectManagmentSystemContext.SaveChangesAsync();
            return Ok();
        }


        [HttpPost("assign-task")]
        [Authorize]
        public async Task<IActionResult> AssignTask(Guid taskId, [FromBody] List<Guid> employeeIds)
        {
           
            var task = await _projectManagmentSystemContext.Tasks.FindAsync(taskId);
            if (task == null)
                return NotFound(new { message = "დავალება ვერ მოიძებნა" });

           
            var employees = await _projectManagmentSystemContext.Employees
                .Where(e => employeeIds.Contains(e.Id))
                .ToListAsync();

            if (!employees.Any())
                return BadRequest(new { message = "მსგავსი თანამშრომელი არ არსებობს" });

           
            foreach (var employee in employees)
            {
                bool alreadyAssigned = await _projectManagmentSystemContext.EmployeesAsignedToTasks
                    .AnyAsync(a => a.EmployeeId == employee.Id && a.TaskId == taskId);

                if (!alreadyAssigned)
                {
                    var assignment = new EmployeesAsignedToTask
                    {
                        Id = Guid.NewGuid(),
                        EmployeeId = employee.Id,
                        TaskId = taskId
                    };

                   await _projectManagmentSystemContext.EmployeesAsignedToTasks.AddAsync(assignment);
                }
            }

            await _projectManagmentSystemContext.SaveChangesAsync();

            return Ok(new
            {
                message = $"დავალება '{task.TaskName}' წარმატებით გადაეცა {employees.Count} თანამშრომელს/თანამშრომლებს"
            });
        }

        [Authorize]
        [HttpPost("AssignTaskToProject")]
        public async Task<IActionResult> AssignTaskToProject(TaskForProjectDTO dto)
        {
            var roleName = User.FindFirstValue("Role");
            if (roleName != "Admin" && roleName != "Manager")
                return Forbid("მხოლოდ მენეჯერს ან ადმინს შეუძლია დავალების პროექტზე მიბმა");

           
            var project = await _projectManagmentSystemContext.Projects.FindAsync(dto.ProjectId);
            var task = await _projectManagmentSystemContext.Tasks.FindAsync(dto.TaskId);

            if (project == null || task == null)
                return NotFound(new { message = "პროექტი ან დავალება ვერ მოიძებნა" });

       
            bool alreadyAssigned = await _projectManagmentSystemContext.TasksForProjects
                .AnyAsync(tp => tp.Id == dto.TaskId && tp.ProjectId == dto.ProjectId);

            if (alreadyAssigned)
                return BadRequest(new { message = "ეს დავალება უკვე მიებულია პროექტზე" });

           
            var relation = new TasksForProject
            {
                Id = dto.TaskId,          
                ProjectId = dto.ProjectId 
            };

            _projectManagmentSystemContext.TasksForProjects.Add(relation);
            await _projectManagmentSystemContext.SaveChangesAsync();

            return Ok(new { message = "დავალება წარმატებით მიება პროექტს" });
        }



    }
}
