using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectManagmentSystem.Models
{
    public partial class Employee
    {
        
        public Guid Id { get; set; }

      
        public string E_Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string E_Password { get; set; } = null!;

        

        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public virtual ICollection<RoleForEachPerson> RoleForEachPeople { get; set; } = new List<RoleForEachPerson>();
        public ICollection<ProjectForEachPerson> ProjectForEachPersons { get; set; }

        
    }
}

