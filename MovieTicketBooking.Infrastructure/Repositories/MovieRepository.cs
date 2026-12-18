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

        public async Task<PagedResult<Movie>> GetPagedMoviesAsync(MovieQueryParams query)
        {
            var moviesQuery = _context.Movies.Where(m => m.IsActive).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim().ToLower();
                moviesQuery = moviesQuery.Where(m =>
                    m.Title.ToLower().Contains(search) ||
                    m.Description.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(query.Genre))
                moviesQuery = moviesQuery.Where(m => m.Genre == query.Genre);

            if (!string.IsNullOrWhiteSpace(query.Language))
                moviesQuery = moviesQuery.Where(m => m.Language == query.Language);

            var totalCount = await moviesQuery.CountAsync();

            var items = await moviesQuery
                .OrderByDescending(m => m.ReleaseDate)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Movie>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }
    }
}