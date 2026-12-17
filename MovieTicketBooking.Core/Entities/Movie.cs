using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public double Rating { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Show> Shows { get; set; } = new List<Show>();
    }
}