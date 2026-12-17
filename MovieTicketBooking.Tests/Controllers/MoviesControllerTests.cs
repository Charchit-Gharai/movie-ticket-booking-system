using Microsoft.AspNetCore.Mvc;
using Moq;
using MovieTicketBooking.API.Controllers;
using MovieTicketBooking.Core.DTOs.Common;
using MovieTicketBooking.Core.DTOs.Movies;
using MovieTicketBooking.Core.Interfaces;
using Xunit;

namespace MovieTicketBooking.Tests.Controllers
{
    public class MoviesControllerTests
    {
        private readonly Mock<IMovieService> _mockService;
        private readonly MoviesController _controller;

        public MoviesControllerTests()
        {
            _mockService = new Mock<IMovieService>();
            _controller = new MoviesController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithMovies()
        {
            var movies = new List<MovieDto>
            {
                new() { Id = 1, Title = "Movie A" },
                new() { Id = 2, Title = "Movie B" }
            };
            _mockService.Setup(s => s.GetAllMoviesAsync()).ReturnsAsync(movies);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<IReadOnlyList<MovieDto>>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(2, response.Data!.Count);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenMovieDoesNotExist()
        {
            _mockService.Setup(s => s.GetMovieByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((MovieDto?)null);

            var result = await _controller.GetById(999);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<MovieDto>>(notFoundResult.Value);
            Assert.False(response.Success);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithMovie_WhenMovieExists()
        {
            var movie = new MovieDto { Id = 1, Title = "Interstellar" };
            _mockService.Setup(s => s.GetMovieByIdAsync(1)).ReturnsAsync(movie);

            var result = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<MovieDto>>(okResult.Value);
            Assert.Equal("Interstellar", response.Data!.Title);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WithNewMovie()
        {
            var createDto = new CreateMovieDto { Title = "New Movie" };
            var createdMovie = new MovieDto { Id = 5, Title = "New Movie" };
            _mockService.Setup(s => s.CreateMovieAsync(createDto)).ReturnsAsync(createdMovie);

            var result = await _controller.Create(createDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var response = Assert.IsType<ApiResponse<MovieDto>>(createdResult.Value);
            Assert.Equal(5, response.Data!.Id);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenMovieDoesNotExist()
        {
            _mockService.Setup(s => s.DeleteMovieAsync(It.IsAny<int>())).ReturnsAsync(false);

            var result = await _controller.Delete(999);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<object>>(notFoundResult.Value);
            Assert.False(response.Success);
        }

        [Fact]
        public async Task Delete_ReturnsOk_WhenMovieDeletedSuccessfully()
        {
            _mockService.Setup(s => s.DeleteMovieAsync(1)).ReturnsAsync(true);

            var result = await _controller.Delete(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<object>>(okResult.Value);
            Assert.True(response.Success);
        }
    }
}