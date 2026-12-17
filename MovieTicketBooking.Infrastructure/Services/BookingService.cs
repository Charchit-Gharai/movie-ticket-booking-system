using MovieTicketBooking.Core.DTOs.Bookings;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;

namespace MovieTicketBooking.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IShowRepository _showRepository;

        public BookingService(IBookingRepository bookingRepository, IShowRepository showRepository)
        {
            _bookingRepository = bookingRepository;
            _showRepository = showRepository;
        }

        public async Task<IReadOnlyList<AvailableSeatDto>> GetAvailableSeatsAsync(int showId)
        {
            var show = await _showRepository.GetShowWithDetailsAsync(showId)
                ?? throw new KeyNotFoundException("Show not found");

            var bookedSeatIds = await _bookingRepository.GetBookedSeatIdsForShowAsync(showId);

            return show.Screen.Seats.Select(seat => new AvailableSeatDto
            {
                SeatId = seat.Id,
                SeatNumber = seat.SeatNumber,
                Row = seat.Row,
                Type = seat.Type.ToString(),
                IsBooked = bookedSeatIds.Contains(seat.Id)
            }).ToList();
        }

        public async Task<BookingResponseDto> CreateBookingAsync(string userId, CreateBookingDto dto)
        {
            var show = await _showRepository.GetShowWithDetailsAsync(dto.ShowId)
                ?? throw new KeyNotFoundException("Show not found");

            var alreadyBookedSeatIds = await _bookingRepository.GetBookedSeatIdsForShowAsync(dto.ShowId);

            var conflictingSeats = dto.SeatIds.Intersect(alreadyBookedSeatIds).ToList();
            if (conflictingSeats.Any())
                throw new InvalidOperationException(
                    $"Seat(s) {string.Join(", ", conflictingSeats)} are already booked for this show.");

            var validSeatIds = show.Screen.Seats.Select(s => s.Id).ToHashSet();
            if (!dto.SeatIds.All(id => validSeatIds.Contains(id)))
                throw new InvalidOperationException("One or more selected seats do not belong to this show's screen.");

            var booking = new Booking
            {
                UserId = userId,
                ShowId = dto.ShowId,
                BookingDate = DateTime.UtcNow,
                Status = BookingStatus.Confirmed,
                TotalAmount = show.TicketPrice * dto.SeatIds.Count,
                BookingSeats = dto.SeatIds.Select(seatId => new BookingSeat { SeatId = seatId }).ToList()
            };

            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            var seatNumbers = show.Screen.Seats
                .Where(s => dto.SeatIds.Contains(s.Id))
                .Select(s => s.SeatNumber)
                .ToList();

            return new BookingResponseDto
            {
                Id = booking.Id,
                MovieTitle = show.Movie.Title,
                TheatreName = show.Screen.Theatre.Name,
                ShowDateTime = show.ShowDateTime,
                SeatNumbers = seatNumbers,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status.ToString(),
                BookingDate = booking.BookingDate
            };
        }

        public async Task<IReadOnlyList<BookingResponseDto>> GetUserBookingsAsync(string userId)
        {
            var bookings = await _bookingRepository.GetUserBookingsAsync(userId);

            return bookings.Select(b => new BookingResponseDto
            {
                Id = b.Id,
                MovieTitle = b.Show.Movie.Title,
                TheatreName = b.Show.Screen.Theatre.Name,
                ShowDateTime = b.Show.ShowDateTime,
                SeatNumbers = b.BookingSeats.Select(bs => bs.Seat.SeatNumber).ToList(),
                TotalAmount = b.TotalAmount,
                Status = b.Status.ToString(),
                BookingDate = b.BookingDate
            }).ToList();
        }

        public async Task<bool> CancelBookingAsync(string userId, int bookingId)
        {
            var booking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            if (booking is null || booking.UserId != userId) return false;

            booking.Status = BookingStatus.Cancelled;
            _bookingRepository.Update(booking);
            return await _bookingRepository.SaveChangesAsync();
        }
    }
}