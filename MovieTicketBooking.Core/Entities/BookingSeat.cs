using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.Entities
{
    // Join entity: which seats belong to which booking
    public class BookingSeat
    {
        public int Id { get; set; }

        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;

        public int SeatId { get; set; }
        public Seat Seat { get; set; } = null!;
    }
}