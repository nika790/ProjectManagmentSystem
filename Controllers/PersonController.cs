using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagmentSystem.Controllers.DTO;
using ProjectManagmentSystem.Controllers.personDTO;
using ProjectManagmentSystem.Controllers.Services.Inteface;
using ProjectManagmentSystem.Controllers.TokenService.accessToken;
using ProjectManagmentSystem.Migrations;
using ProjectManagmentSystem.Models;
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
            var accessToken = _tokenServiceInterface.GenerateToken(loginDto);
            var refreshTokenn = _tokenServiceInterface.GenerateRefreshToken(login);
            return Ok(new
            {
                accessToken,
                refreshToken = refreshTokenn.Result?.Token
            });


        }


        [Authorize]
        [HttpPost("projects")]
        
        public async Task<ActionResult> CreateProject([FromBody] AdminDto dto)
        {
            //Console.WriteLine("heloo");
            //if (!ModelState.IsValid) return BadRequest(ModelState);

            //var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //if (string.IsNullOrWhiteSpace(userIdStr)) return Unauthorized();

            //var project = new Project
            //{
            //    ProjectId = Guid.NewGuid(),
            //    ProjectName = dto.ProjectName,
            //    Description = dto.Description,
            //    CreatedDate = DateTime.Now,
            //    CreatedBy = Guid.Parse(userIdStr)
            //};

            //await _projectManagmentSystemContext.Projects.AddAsync(project);
            //await _projectManagmentSystemContext.SaveChangesAsync();
            return Ok("dad");
        }

        [HttpPut("projects/{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateProject(Guid id, [FromBody] AdminDto dto)
        {
            var project = await _projectManagmentSystemContext.Projects.FindAsync(id);
            if (project == null) return NotFound("პროექტი არ არსებობს");

            project.ProjectName = dto.ProjectName;
            project.Description = dto.Description;
            await _projectManagmentSystemContext.SaveChangesAsync();
            return Ok(project);
        }

        [HttpDelete("projects/{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteProject(Guid id)
        {
            var project = await _projectManagmentSystemContext.Projects.FindAsync(id);
            if (project == null) return NotFound();

            _projectManagmentSystemContext.Projects.Remove(project);
            await _projectManagmentSystemContext.SaveChangesAsync();
            return NoContent();
        }


    }
}
