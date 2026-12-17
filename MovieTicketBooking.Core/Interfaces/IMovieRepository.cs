using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.Core.Interfaces
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<IReadOnlyList<Movie>> GetActiveMoviesAsync();
    }
}