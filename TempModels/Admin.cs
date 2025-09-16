using System;
using System.Collections.Generic;

namespace FilmTicketApp.TempModels;

public partial class Admin
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public string? LastLogin { get; set; }

    public int IsActive { get; set; }
}
