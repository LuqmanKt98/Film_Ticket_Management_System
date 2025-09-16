using System;
using System.Collections.Generic;

namespace FilmTicketApp.TempModels;

public partial class TicketType
{
    public int Id { get; set; }

    public int Category { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public int Is3D { get; set; }

    public int IsReduced { get; set; }

    public virtual ICollection<TicketReservation> TicketReservations { get; set; } = new List<TicketReservation>();
}
