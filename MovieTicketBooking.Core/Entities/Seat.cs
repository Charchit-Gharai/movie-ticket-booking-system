using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.Entities
{
    public enum SeatType
    {
        Normal = 0,
        Premium = 1,
        Recliner = 2
    }

    public class Seat
    {
        public int Id { get; set; }
        public string SeatNumber { get; set; } = string.Empty; // e.g. "A1"
        public string Row { get; set; } = string.Empty;
        public SeatType Type { get; set; } = SeatType.Normal;

        public int ScreenId { get; set; }
        public Screen Screen { get; set; } = null!;

        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    }
}
