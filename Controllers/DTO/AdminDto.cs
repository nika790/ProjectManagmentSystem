using System.ComponentModel.DataAnnotations;

namespace ProjectManagmentSystem.Controllers.DTO
{
    public class AdminDto
    {
       
            [Required, StringLength(100)]
            public string ProjectName { get; set; }
            public string? Description { get; set; }
            

    }
}
