using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Theatre> Theatres { get; set; }
        public DbSet<Screen> Screens { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Show> Shows { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingSeat> BookingSeats { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Screen>()
                .HasOne(s => s.Theatre)
                .WithMany(t => t.Screens)
                .HasForeignKey(s => s.TheatreId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Seat>()
                .HasOne(s => s.Screen)
                .WithMany(sc => sc.Seats)
                .HasForeignKey(s => s.ScreenId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Show>()
                .HasOne(sh => sh.Movie)
                .WithMany(m => m.Shows)
                .HasForeignKey(sh => sh.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Show>()
                .HasOne(sh => sh.Screen)
                .WithMany(sc => sc.Shows)
                .HasForeignKey(sh => sh.ScreenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.Show)
                .WithMany(sh => sh.Bookings)
                .HasForeignKey(b => b.ShowId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<BookingSeat>()
                .HasOne(bs => bs.Booking)
                .WithMany(b => b.BookingSeats)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<BookingSeat>()
                .HasOne(bs => bs.Seat)
                .WithMany(s => s.BookingSeats)
                .HasForeignKey(bs => bs.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate seat numbers within the same screen
            builder.Entity<Seat>()
                .HasIndex(s => new { s.ScreenId, s.SeatNumber })
                .IsUnique();

            // Prevent the same seat being double-booked for the same booking row-wise
            builder.Entity<BookingSeat>()
                .HasIndex(bs => new { bs.BookingId, bs.SeatId })
                .IsUnique();

            // Decimal precision (avoids EF Core warning + SQL Server truncation issues)
            builder.Entity<Show>().Property(s => s.TicketPrice).HasColumnType("decimal(10,2)");
            builder.Entity<Booking>().Property(b => b.TotalAmount).HasColumnType("decimal(10,2)");
        }
    }
}