using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTicketBooking.Core.DTOs.Bookings;
using MovieTicketBooking.Core.DTOs.Common;
using MovieTicketBooking.Core.Interfaces;

namespace MovieTicketBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // every endpoint in this controller requires a valid JWT
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        public BookingsController(IBookingService bookingService) => _bookingService = bookingService;

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;

        [HttpGet("available-seats/{showId:int}")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<AvailableSeatDto>>>> GetAvailableSeats(int showId)
        {
            try
            {
                var seats = await _bookingService.GetAvailableSeatsAsync(showId);
                return Ok(ApiResponse<IReadOnlyList<AvailableSeatDto>>.SuccessResponse(seats));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<IReadOnlyList<AvailableSeatDto>>.FailResponse(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> CreateBooking(CreateBookingDto dto)
        {
            try
            {
                var booking = await _bookingService.CreateBookingAsync(CurrentUserId, dto);
                return Ok(ApiResponse<BookingResponseDto>.SuccessResponse(booking, "Booking confirmed!"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<BookingResponseDto>.FailResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<BookingResponseDto>.FailResponse(ex.Message));
            }
        }

        [HttpGet("my-bookings")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<BookingResponseDto>>>> GetMyBookings()
        {
            var bookings = await _bookingService.GetUserBookingsAsync(CurrentUserId);
            return Ok(ApiResponse<IReadOnlyList<BookingResponseDto>>.SuccessResponse(bookings));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> CancelBooking(int id)
        {
            var cancelled = await _bookingService.CancelBookingAsync(CurrentUserId, id);
            if (!cancelled)
                return NotFound(ApiResponse<object>.FailResponse("Booking not found or doesn't belong to you."));

            return Ok(ApiResponse<object>.SuccessResponse(new { }, "Booking cancelled successfully"));
        }
    }
}