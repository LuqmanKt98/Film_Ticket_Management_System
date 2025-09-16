using System;
using System.Collections.Generic;

namespace FilmTicketApp.TempModels;

public partial class Seat
{
    public int Id { get; set; }

    public int Row { get; set; }

    public int SeatNumber { get; set; }

    public int IsOccupied { get; set; }

    public int CinemaId { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? SessionId { get; set; }

    public virtual Cinema Cinema { get; set; } = null!;

    public virtual Session? Session { get; set; }

    public virtual ICollection<TicketReservation> TicketReservations { get; set; } = new List<TicketReservation>();
}
