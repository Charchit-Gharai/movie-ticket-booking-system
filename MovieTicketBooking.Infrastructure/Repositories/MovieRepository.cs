using Microsoft.EntityFrameworkCore;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;
using MovieTicketBooking.Infrastructure.Data;

namespace MovieTicketBooking.Infrastructure.Repositories
{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        public MovieRepository(AppDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Movie>> GetActiveMoviesAsync() =>
            await _context.Movies.Where(m => m.IsActive).ToListAsync();
    }
}