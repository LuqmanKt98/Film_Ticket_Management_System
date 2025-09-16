using System;
using System.Collections.Generic;

namespace FilmTicketApp.TempModels;

public partial class Cinema
{
    public int Id { get; set; }

    public string Logo { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
