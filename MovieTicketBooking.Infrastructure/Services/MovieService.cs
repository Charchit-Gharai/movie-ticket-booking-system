using MovieTicketBooking.Core.DTOs.Movies;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;

namespace MovieTicketBooking.Infrastructure.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository) => _movieRepository = movieRepository;

        public async Task<IReadOnlyList<MovieDto>> GetAllMoviesAsync()
        {
            var movies = await _movieRepository.GetActiveMoviesAsync();
            return movies.Select(MapToDto).ToList();
        }

        public async Task<MovieDto?> GetMovieByIdAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            return movie is null ? null : MapToDto(movie);
        }

        public async Task<MovieDto> CreateMovieAsync(CreateMovieDto dto)
        {
            var movie = new Movie
            {
                Title = dto.Title,
                Description = dto.Description,
                Genre = dto.Genre,
                Language = dto.Language,
                DurationMinutes = dto.DurationMinutes,
                PosterUrl = dto.PosterUrl,
                ReleaseDate = dto.ReleaseDate,
                IsActive = true
            };

            await _movieRepository.AddAsync(movie);
            await _movieRepository.SaveChangesAsync();

            return MapToDto(movie);
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie is null) return false;

            movie.IsActive = false; // soft delete
            _movieRepository.Update(movie);
            return await _movieRepository.SaveChangesAsync();
        }

        public async Task<PagedMovieDto> GetPagedMoviesAsync(MovieQueryParams query)
        {
            var paged = await _movieRepository.GetPagedMoviesAsync(query);

            return new PagedMovieDto
            {
                Items = paged.Items.Select(MapToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages
            };
        }

        private static MovieDto MapToDto(Movie m) => new()
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            Genre = m.Genre,
            Language = m.Language,
            DurationMinutes = m.DurationMinutes,
            PosterUrl = m.PosterUrl,
            ReleaseDate = m.ReleaseDate,
            Rating = m.Rating
        };
    }
}
