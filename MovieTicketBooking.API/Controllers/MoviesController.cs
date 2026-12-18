using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTicketBooking.Core.DTOs.Common;
using MovieTicketBooking.Core.DTOs.Movies;
using MovieTicketBooking.Core.Interfaces;

namespace MovieTicketBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        public MoviesController(IMovieService movieService) => _movieService = movieService;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<MovieDto>>>> GetAll()
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return Ok(ApiResponse<IReadOnlyList<MovieDto>>.SuccessResponse(movies));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<MovieDto>>> GetById(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie is null)
                return NotFound(ApiResponse<MovieDto>.FailResponse("Movie not found."));

            return Ok(ApiResponse<MovieDto>.SuccessResponse(movie));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<MovieDto>>> Create(CreateMovieDto dto)
        {
            var movie = await _movieService.CreateMovieAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = movie.Id },
                ApiResponse<MovieDto>.SuccessResponse(movie, "Movie created successfully"));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var deleted = await _movieService.DeleteMovieAsync(id);
            if (!deleted)
                return NotFound(ApiResponse<object>.FailResponse("Movie not found."));

            return Ok(ApiResponse<object>.SuccessResponse(new { }, "Movie deleted successfully"));
        }

        [HttpGet("search")]
        public async Task<ActionResult<ApiResponse<PagedMovieDto>>> Search(
        [FromQuery] string? search,
        [FromQuery] string? genre,
        [FromQuery] string? language,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
        {
            var query = new MovieQueryParams
            {
                Search = search,
                Genre = genre,
                Language = language,
                Page = page,
                PageSize = pageSize
            };

            var result = await _movieService.GetPagedMoviesAsync(query);
            return Ok(ApiResponse<PagedMovieDto>.SuccessResponse(result));
        }
    }
}