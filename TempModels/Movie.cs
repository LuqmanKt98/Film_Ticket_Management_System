using System;
using System.Collections.Generic;

namespace FilmTicketApp.TempModels;

public partial class Movie
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int DurationMinutes { get; set; }

    public string Genre { get; set; } = null!;

    public string Rating { get; set; } = null!;

    public DateTime ReleaseDate { get; set; }

    public string? PosterImageUrl { get; set; }

    public int IsActive { get; set; }

    public string? Cast { get; set; }

    public string? Director { get; set; }

    public string? Language { get; set; }

    public string? TrailerUrl { get; set; }

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
