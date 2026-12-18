namespace MovieTicketBooking.Core.DTOs.Movies
{
    public class PagedMovieDto
    {
        public List<MovieDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}