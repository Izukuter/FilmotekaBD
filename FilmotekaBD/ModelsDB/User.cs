using System;
using System.Collections.Generic;

namespace FilmotekaBD.ModelsDB;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string? Email { get; set; }

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public DateTime? RegisteredAt { get; set; }
}
