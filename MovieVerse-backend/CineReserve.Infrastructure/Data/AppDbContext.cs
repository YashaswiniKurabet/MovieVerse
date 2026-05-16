using CineReserve.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();

    public DbSet<Showtime> Showtimes => Set<Showtime>();

    public DbSet<Seat> Seats => Set<Seat>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<TicketDetail> TicketDetails => Set<TicketDetail>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TicketDetail>()
            .HasIndex(x => new
            {
                x.ShowtimeId,
                x.RowNumber,
                x.SeatNumber
            })
            .IsUnique();

        modelBuilder.Entity<Booking>()
            .Property(x => x.TotalAmount)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Showtime>()
            .Property(x => x.BasePrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<TicketDetail>()
            .Property(x => x.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<User>()
            .Property(x => x.CreditBalance)
            .HasColumnType("decimal(18,2)");

        base.OnModelCreating(modelBuilder);
    }
}