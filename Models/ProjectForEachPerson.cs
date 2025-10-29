using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models;

public partial class ProjectForEachPerson
{
    public Guid Id { get; set; }

   
    public Guid ProjectId { get; set; }

    public Guid EmployeeId { get; set; }

    public Project Project { get; set; }
    public Employee Employee { get; set; }

    



}

