using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.Core.Interfaces
{
    public interface IShowRepository : IGenericRepository<Show>
    {
        Task<IReadOnlyList<Show>> GetShowsByMovieAsync(int movieId);
        Task<Show?> GetShowWithDetailsAsync(int showId);
    }
}