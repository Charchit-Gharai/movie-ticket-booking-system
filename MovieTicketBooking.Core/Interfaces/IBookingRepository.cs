using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.Core.Interfaces
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<IReadOnlyList<Booking>> GetUserBookingsAsync(string userId);
        Task<Booking?> GetBookingWithDetailsAsync(int bookingId);
        Task<IReadOnlyList<int>> GetBookedSeatIdsForShowAsync(int showId);
    }
}