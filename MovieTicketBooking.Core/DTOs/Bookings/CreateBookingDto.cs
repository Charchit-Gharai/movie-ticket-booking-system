using System.ComponentModel.DataAnnotations;

namespace MovieTicketBooking.Core.DTOs.Bookings
{
    public class CreateBookingDto
    {
        [Required] public int ShowId { get; set; }
        [Required, MinLength(1)] public List<int> SeatIds { get; set; } = new();
    }
}