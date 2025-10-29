using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models;

public partial class Task
{
    public Guid Id { get; set; }

    public string? TaskName { get; set; }

    public virtual ICollection<EmployeesAsignedToTask> EmployeesAsignedToTasks { get; set; } = new List<EmployeesAsignedToTask>();

    Project Project  { get; set; }
}
