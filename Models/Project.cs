using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models;

public partial class Project
{
    public Guid ProjectId { get; set; }

    public string ProjectName { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public Guid CreatedBy { get; set; }

    public string Description { get; set; } = null!;
}
