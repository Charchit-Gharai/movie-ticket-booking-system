using Microsoft.EntityFrameworkCore;
using MovieTicketBooking.Core.DTOs.Bookings;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Infrastructure.Data;
using MovieTicketBooking.Infrastructure.Repositories;
using MovieTicketBooking.Infrastructure.Services;
using Xunit;

namespace MovieTicketBooking.Tests.Services
{
    public class BookingServiceTests
    {
        private static AppDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private static async Task<(Show show, Seat seatA1, Seat seatA2)> SeedShowWithSeatsAsync(AppDbContext context)
        {
            var theatre = new Theatre { Name = "Test Theatre", City = "Test City", Address = "Test Address" };
            var screen = new Screen { Name = "Screen 1", TotalSeats = 2, Theatre = theatre };
            var seatA1 = new Seat { SeatNumber = "A1", Row = "A", Screen = screen };
            var seatA2 = new Seat { SeatNumber = "A2", Row = "A", Screen = screen };
            screen.Seats = new List<Seat> { seatA1, seatA2 };

            var movie = new Movie { Title = "Test Movie" };
            var show = new Show
            {
                Movie = movie,
                Screen = screen,
                ShowDateTime = DateTime.UtcNow.AddDays(1),
                TicketPrice = 200m
            };

            context.Shows.Add(show);
            await context.SaveChangesAsync();

            return (show, seatA1, seatA2);
        }

        [Fact]
        public async Task CreateBookingAsync_Succeeds_WhenSeatsAreAvailable()
        {
            await using var context = CreateInMemoryContext();
            var (show, seatA1, seatA2) = await SeedShowWithSeatsAsync(context);

            var bookingRepo = new BookingRepository(context);
            var showRepo = new ShowRepository(context);
            var service = new BookingService(bookingRepo, showRepo);

            var dto = new CreateBookingDto { ShowId = show.Id, SeatIds = new List<int> { seatA1.Id, seatA2.Id } };

            var result = await service.CreateBookingAsync("user-123", dto);

            Assert.Equal(400m, result.TotalAmount); // 200 * 2 seats
            Assert.Equal(2, result.SeatNumbers.Count);
            Assert.Equal("Confirmed", result.Status);
        }

        [Fact]
        public async Task CreateBookingAsync_Throws_WhenSeatAlreadyBooked()
        {
            await using var context = CreateInMemoryContext();
            var (show, seatA1, seatA2) = await SeedShowWithSeatsAsync(context);

            var bookingRepo = new BookingRepository(context);
            var showRepo = new ShowRepository(context);
            var service = new BookingService(bookingRepo, showRepo);

            // First booking takes seat A1
            await service.CreateBookingAsync("user-1", new CreateBookingDto
            {
                ShowId = show.Id,
                SeatIds = new List<int> { seatA1.Id }
            });

            // Second user tries to book the same seat
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateBookingAsync("user-2", new CreateBookingDto
                {
                    ShowId = show.Id,
                    SeatIds = new List<int> { seatA1.Id }
                }));

            Assert.Contains("already booked", ex.Message);
        }

        [Fact]
        public async Task CreateBookingAsync_Throws_WhenShowDoesNotExist()
        {
            await using var context = CreateInMemoryContext();
            var bookingRepo = new BookingRepository(context);
            var showRepo = new ShowRepository(context);
            var service = new BookingService(bookingRepo, showRepo);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                service.CreateBookingAsync("user-1", new CreateBookingDto
                {
                    ShowId = 999,
                    SeatIds = new List<int> { 1 }
                }));
        }

        [Fact]
        public async Task CancelBookingAsync_FreesSeat_ForFutureBookings()
        {
            await using var context = CreateInMemoryContext();
            var (show, seatA1, _) = await SeedShowWithSeatsAsync(context);

            var bookingRepo = new BookingRepository(context);
            var showRepo = new ShowRepository(context);
            var service = new BookingService(bookingRepo, showRepo);

            var booking = await service.CreateBookingAsync("user-1", new CreateBookingDto
            {
                ShowId = show.Id,
                SeatIds = new List<int> { seatA1.Id }
            });

            var cancelled = await service.CancelBookingAsync("user-1", booking.Id);
            Assert.True(cancelled);

            // Seat should now be available again for a new booking
            var secondBooking = await service.CreateBookingAsync("user-2", new CreateBookingDto
            {
                ShowId = show.Id,
                SeatIds = new List<int> { seatA1.Id }
            });

            Assert.NotNull(secondBooking);
        }

        [Fact]
        public async Task CancelBookingAsync_ReturnsFalse_WhenBookingBelongsToDifferentUser()
        {
            await using var context = CreateInMemoryContext();
            var (show, seatA1, _) = await SeedShowWithSeatsAsync(context);

            var bookingRepo = new BookingRepository(context);
            var showRepo = new ShowRepository(context);
            var service = new BookingService(bookingRepo, showRepo);

            var booking = await service.CreateBookingAsync("user-1", new CreateBookingDto
            {
                ShowId = show.Id,
                SeatIds = new List<int> { seatA1.Id }
            });

            // user-2 tries to cancel user-1's booking
            var result = await service.CancelBookingAsync("user-2", booking.Id);

            Assert.False(result);
        }
    }
}