using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models;

public partial class TasksForProject
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }
}
