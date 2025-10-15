using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectManagmentSystem.Models
{
    public partial class RoleForEachPerson
    {
        [Key]
        public Guid Id { get; set; }

        [Column("Employee_Id")]   
        public Guid Employee_Id { get; set; }

        [Column("Role_Id")]      
        public Guid Role_Id { get; set; }

        [ForeignKey("Employee_Id")]
        public virtual Employee Employee { get; set; } = null!;

        [ForeignKey("Role_Id")]
        public virtual Role Role { get; set; } = null!;
    }
}
