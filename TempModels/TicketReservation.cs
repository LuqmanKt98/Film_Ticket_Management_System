using System;
using System.Collections.Generic;

namespace FilmTicketApp.TempModels;

public partial class TicketReservation
{
    public int Id { get; set; }

    public string BookingReference { get; set; } = null!;

    public string? CancelledDate { get; set; }

    public string? CustomerEmail { get; set; }

    public string? CustomerName { get; set; }

    public int IsActive { get; set; }

    public string ReservationDate { get; set; } = null!;

    public int SeatId { get; set; }

    public int SessionId { get; set; }

    public int TicketTypeId { get; set; }

    public string TotalAmount { get; set; } = null!;

    public virtual Seat Seat { get; set; } = null!;

    public virtual Session Session { get; set; } = null!;

    public virtual TicketType TicketType { get; set; } = null!;
}
