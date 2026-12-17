using System.ComponentModel.DataAnnotations;

namespace MovieTicketBooking.Core.DTOs.Movies
{
    public class CreateMovieDto
    {
        [Required] public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        [Range(1, 500)] public int DurationMinutes { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
    }
}