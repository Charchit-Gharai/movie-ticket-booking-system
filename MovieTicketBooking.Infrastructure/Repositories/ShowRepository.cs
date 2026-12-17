using Microsoft.EntityFrameworkCore;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;
using MovieTicketBooking.Infrastructure.Data;

namespace MovieTicketBooking.Infrastructure.Repositories
{
    public class ShowRepository : GenericRepository<Show>, IShowRepository
    {
        public ShowRepository(AppDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Show>> GetShowsByMovieAsync(int movieId) =>
            await _context.Shows
                .Include(s => s.Movie)
                .Include(s => s.Screen).ThenInclude(sc => sc.Theatre)
                .Where(s => s.MovieId == movieId && s.ShowDateTime > DateTime.UtcNow)
                .OrderBy(s => s.ShowDateTime)
                .ToListAsync();

        public async Task<Show?> GetShowWithDetailsAsync(int showId) =>
            await _context.Shows
                .Include(s => s.Movie)
                .Include(s => s.Screen).ThenInclude(sc => sc.Theatre)
                .Include(s => s.Screen).ThenInclude(sc => sc.Seats)
                .FirstOrDefaultAsync(s => s.Id == showId);
    }
}