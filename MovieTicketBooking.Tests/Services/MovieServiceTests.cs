using Microsoft.EntityFrameworkCore;
using MovieTicketBooking.Core.DTOs.Movies;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Infrastructure.Data;
using MovieTicketBooking.Infrastructure.Repositories;
using MovieTicketBooking.Infrastructure.Services;
using Xunit;

namespace MovieTicketBooking.Tests.Services
{
    public class MovieServiceTests
    {
        private static AppDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB per test — avoids cross-test pollution
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetAllMoviesAsync_ReturnsOnlyActiveMovies()
        {
            // Arrange
            await using var context = CreateInMemoryContext();
            context.Movies.AddRange(
                new Movie { Title = "Active Movie", IsActive = true },
                new Movie { Title = "Inactive Movie", IsActive = false }
            );
            await context.SaveChangesAsync();

            var repository = new MovieRepository(context);
            var service = new MovieService(repository);

            // Act
            var result = await service.GetAllMoviesAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("Active Movie", result[0].Title);
        }

        [Fact]
        public async Task GetMovieByIdAsync_ReturnsNull_WhenMovieDoesNotExist()
        {
            await using var context = CreateInMemoryContext();
            var repository = new MovieRepository(context);
            var service = new MovieService(repository);

            var result = await service.GetMovieByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateMovieAsync_AddsMovieAndReturnsItWithGeneratedId()
        {
            await using var context = CreateInMemoryContext();
            var repository = new MovieRepository(context);
            var service = new MovieService(repository);

            var dto = new CreateMovieDto
            {
                Title = "New Movie",
                Genre = "Drama",
                Language = "English",
                DurationMinutes = 120,
                ReleaseDate = DateTime.UtcNow
            };

            var result = await service.CreateMovieAsync(dto);

            Assert.True(result.Id > 0);
            Assert.Equal("New Movie", result.Title);
            Assert.Equal(1, await context.Movies.CountAsync());
        }

        [Fact]
        public async Task DeleteMovieAsync_SoftDeletesMovie_WhenMovieExists()
        {
            await using var context = CreateInMemoryContext();
            var movie = new Movie { Title = "To Delete", IsActive = true };
            context.Movies.Add(movie);
            await context.SaveChangesAsync();

            var repository = new MovieRepository(context);
            var service = new MovieService(repository);

            var result = await service.DeleteMovieAsync(movie.Id);

            Assert.True(result);
            var deletedMovie = await context.Movies.FindAsync(movie.Id);
            Assert.NotNull(deletedMovie);
            Assert.False(deletedMovie!.IsActive); // soft delete — row still exists, just inactive
        }

        [Fact]
        public async Task DeleteMovieAsync_ReturnsFalse_WhenMovieDoesNotExist()
        {
            await using var context = CreateInMemoryContext();
            var repository = new MovieRepository(context);
            var service = new MovieService(repository);

            var result = await service.DeleteMovieAsync(999);

            Assert.False(result);
        }
    }
}