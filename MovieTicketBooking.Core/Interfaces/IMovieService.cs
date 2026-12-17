using MovieTicketBooking.Core.DTOs.Movies;

namespace MovieTicketBooking.Core.Interfaces
{
    public interface IMovieService
    {
        Task<IReadOnlyList<MovieDto>> GetAllMoviesAsync();
        Task<MovieDto?> GetMovieByIdAsync(int id);
        Task<MovieDto> CreateMovieAsync(CreateMovieDto dto);
        Task<bool> DeleteMovieAsync(int id);
    }
}