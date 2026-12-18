using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.Core.Interfaces
{
    public class MovieQueryParams
    {
        public string? Search { get; set; }
        public string? Genre { get; set; }
        public string? Language { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<IReadOnlyList<Movie>> GetActiveMoviesAsync();
        Task<PagedResult<Movie>> GetPagedMoviesAsync(MovieQueryParams query);
    }
}