using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.Entities
{
    public class Screen
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // e.g. "Screen 1", "IMAX"
        public int TotalSeats { get; set; }

        public int TheatreId { get; set; }
        public Theatre Theatre { get; set; } = null!;

        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
        public ICollection<Show> Shows { get; set; } = new List<Show>();
    }
}