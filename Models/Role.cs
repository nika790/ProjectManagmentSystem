using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models;

public partial class Role
{
    public Guid Id { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<RoleForEachPerson> RoleForEachPeople { get; set; } = new List<RoleForEachPerson>();
}
