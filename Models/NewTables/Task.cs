using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models.NewTables;

public partial class Task
{
    public Guid Id { get; set; }

    public string? TaskName { get; set; }
}
