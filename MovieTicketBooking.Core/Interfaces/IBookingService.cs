using MovieTicketBooking.Core.DTOs.Bookings;

namespace MovieTicketBooking.Core.Interfaces
{
    public interface IBookingService
    {
        Task<IReadOnlyList<AvailableSeatDto>> GetAvailableSeatsAsync(int showId);
        Task<BookingResponseDto> CreateBookingAsync(string userId, CreateBookingDto dto);
        Task<IReadOnlyList<BookingResponseDto>> GetUserBookingsAsync(string userId);
        Task<bool> CancelBookingAsync(string userId, int bookingId);
    }
}