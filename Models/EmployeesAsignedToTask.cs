using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models;

public partial class EmployeesAsignedToTask
{
    public Guid? Id { get; set; }

    public Guid TaskId { get; set; }

    public Guid EmployeeId { get; set; }

    public virtual Task Task { get; set; } = null!;
}
