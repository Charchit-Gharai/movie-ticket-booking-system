using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.DTOs.Bookings
{
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string TheatreName { get; set; } = string.Empty;
        public DateTime ShowDateTime { get; set; }
        public List<string> SeatNumbers { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
    }
}