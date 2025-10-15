using System;
using System.Collections.Generic;

namespace ProjectManagmentSystem.Models;

public partial class RefreshToken
{
    public Guid RefreshTokenId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime Expiration { get; set; }

    public Guid EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
