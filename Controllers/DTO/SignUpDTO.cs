using System.ComponentModel.DataAnnotations;

namespace ProjectManagmentSystem.Controllers.DTO
{
    public class SignUpDTO
    {
        [Required(ErrorMessage = "სახელი სავალდებულოა")]

        public string E_Name { get; set; }

        [Required(ErrorMessage = "გვარი სავალდებულოა")]
        public string Surname { get; set; }


        [Required(ErrorMessage = "პაროლი სავალდებულოა")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "პაროლი უნდა შედგებოდეს მინიმუმ 8 სიმბოლოსგან")]
        [DataType(DataType.Password)]
        public string E_Password { get; set; }
    }
}
