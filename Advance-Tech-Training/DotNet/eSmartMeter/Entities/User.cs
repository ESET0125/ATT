using System;
using System.Collections.Generic;

namespace eSmartMeter.Entities;

public partial class User
{
    public long Userid { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = string.Empty!;
    public string Displayname { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateTime? Lastloginutc { get; set; }

    public bool Isactive { get; set; }

    public string Roles { get; set; } = string.Empty;
    public string RefreshToken { get; internal set; }
    public DateTime RefreshTokenExpiry { get; internal set; }
    
}
