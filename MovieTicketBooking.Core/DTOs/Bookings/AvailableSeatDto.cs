using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.DTOs.Bookings
{
    public class AvailableSeatDto
    {
        public int SeatId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string Row { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsBooked { get; set; }
    }
}