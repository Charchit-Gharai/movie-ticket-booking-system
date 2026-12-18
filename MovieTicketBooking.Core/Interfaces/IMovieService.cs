using MovieTicketBooking.Core.DTOs.Movies;

namespace MovieTicketBooking.Core.Interfaces
{
    public interface IMovieService
    {
        Task<IReadOnlyList<MovieDto>> GetAllMoviesAsync();
        Task<MovieDto?> GetMovieByIdAsync(int id);
        Task<MovieDto> CreateMovieAsync(CreateMovieDto dto);
        Task<PagedMovieDto> GetPagedMoviesAsync(MovieQueryParams query);
        Task<bool> DeleteMovieAsync(int id);
    }
}