using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FilmTicketApp.TempModels;

public partial class FilmTicketAppContext : DbContext
{
    public FilmTicketAppContext(DbContextOptions<FilmTicketAppContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Cinema> Cinemas { get; set; }

    public virtual DbSet<EfmigrationsLock> EfmigrationsLocks { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<Seat> Seats { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<TicketReservation> TicketReservations { get; set; }

    public virtual DbSet<TicketType> TicketTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EfmigrationsLock>(entity =>
        {
            entity.ToTable("__EFMigrationsLock");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasIndex(e => new { e.CinemaId, e.Row, e.SeatNumber }, "IX_Seats_CinemaId_Row_SeatNumber").IsUnique();

            entity.HasIndex(e => e.SessionId, "IX_Seats_SessionId");

            entity.HasOne(d => d.Cinema).WithMany(p => p.Seats)
                .HasForeignKey(d => d.CinemaId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Session).WithMany(p => p.Seats).HasForeignKey(d => d.SessionId);
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasIndex(e => e.CinemaId, "IX_Sessions_CinemaId");

            entity.HasIndex(e => e.MovieId, "IX_Sessions_MovieId");

            entity.HasOne(d => d.Cinema).WithMany(p => p.Sessions)
                .HasForeignKey(d => d.CinemaId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Movie).WithMany(p => p.Sessions)
                .HasForeignKey(d => d.MovieId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TicketReservation>(entity =>
        {
            entity.HasIndex(e => e.BookingReference, "IX_TicketReservations_BookingReference").IsUnique();

            entity.HasIndex(e => e.SeatId, "IX_TicketReservations_SeatId");

            entity.HasIndex(e => e.SessionId, "IX_TicketReservations_SessionId");

            entity.HasIndex(e => e.TicketTypeId, "IX_TicketReservations_TicketTypeId");

            entity.HasOne(d => d.Seat).WithMany(p => p.TicketReservations)
                .HasForeignKey(d => d.SeatId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Session).WithMany(p => p.TicketReservations)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.TicketType).WithMany(p => p.TicketReservations)
                .HasForeignKey(d => d.TicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
