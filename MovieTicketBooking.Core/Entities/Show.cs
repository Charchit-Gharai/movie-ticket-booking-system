using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.Entities
{
    public class Show
    {
        public int Id { get; set; }
        public DateTime ShowDateTime { get; set; }
        public decimal TicketPrice { get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;

        public int ScreenId { get; set; }
        public Screen Screen { get; set; } = null!;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}