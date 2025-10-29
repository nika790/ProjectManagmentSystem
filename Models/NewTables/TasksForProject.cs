using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models.NewTables;

public partial class TasksForProject
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }
}
