using System;
using System.Collections.Generic;

namespace FilmTicketApp.TempModels;

public partial class Session
{
    public int Id { get; set; }

    public DateTime SessionDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public int IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public int MovieId { get; set; }

    public int CinemaId { get; set; }

    public virtual Cinema Cinema { get; set; } = null!;

    public virtual Movie Movie { get; set; } = null!;

    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();

    public virtual ICollection<TicketReservation> TicketReservations { get; set; } = new List<TicketReservation>();
}
