using Microsoft.EntityFrameworkCore;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;
using MovieTicketBooking.Infrastructure.Data;

namespace MovieTicketBooking.Infrastructure.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Booking>> GetUserBookingsAsync(string userId) =>
            await _context.Bookings
                .Include(b => b.Show).ThenInclude(s => s.Movie)
                .Include(b => b.Show).ThenInclude(s => s.Screen).ThenInclude(sc => sc.Theatre)
                .Include(b => b.BookingSeats).ThenInclude(bs => bs.Seat)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

        public async Task<Booking?> GetBookingWithDetailsAsync(int bookingId) =>
            await _context.Bookings
                .Include(b => b.Show).ThenInclude(s => s.Movie)
                .Include(b => b.Show).ThenInclude(s => s.Screen).ThenInclude(sc => sc.Theatre)
                .Include(b => b.BookingSeats).ThenInclude(bs => bs.Seat)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

        public async Task<IReadOnlyList<int>> GetBookedSeatIdsForShowAsync(int showId) =>
            await _context.Bookings
                .Where(b => b.ShowId == showId && b.Status != BookingStatus.Cancelled)
                .SelectMany(b => b.BookingSeats.Select(bs => bs.SeatId))
                .ToListAsync();
    }
}