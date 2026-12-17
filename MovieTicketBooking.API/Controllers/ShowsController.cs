using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTicketBooking.Core.DTOs.Common;
using MovieTicketBooking.Core.DTOs.Shows;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;

namespace MovieTicketBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowsController : ControllerBase
    {
        private readonly IShowRepository _showRepository;

        public ShowsController(IShowRepository showRepository) => _showRepository = showRepository;

        [HttpGet("movie/{movieId:int}")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<ShowDto>>>> GetByMovie(int movieId)
        {
            var shows = await _showRepository.GetShowsByMovieAsync(movieId);

            var dtos = shows.Select(s => new ShowDto
            {
                Id = s.Id,
                ShowDateTime = s.ShowDateTime,
                TicketPrice = s.TicketPrice,
                MovieId = s.MovieId,
                MovieTitle = s.Movie.Title,
                ScreenId = s.ScreenId,
                ScreenName = s.Screen.Name,
                TheatreName = s.Screen.Theatre.Name
            }).ToList();

            return Ok(ApiResponse<IReadOnlyList<ShowDto>>.SuccessResponse(dtos));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ShowDto>>> GetById(int id)
        {
            var show = await _showRepository.GetShowWithDetailsAsync(id);
            if (show is null)
                return NotFound(ApiResponse<ShowDto>.FailResponse("Show not found."));

            var dto = new ShowDto
            {
                Id = show.Id,
                ShowDateTime = show.ShowDateTime,
                TicketPrice = show.TicketPrice,
                MovieId = show.MovieId,
                MovieTitle = show.Movie.Title,
                ScreenId = show.ScreenId,
                ScreenName = show.Screen.Name,
                TheatreName = show.Screen.Theatre.Name
            };

            return Ok(ApiResponse<ShowDto>.SuccessResponse(dto));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<Show>>> Create(CreateShowDto dto)
        {
            var show = new Show
            {
                MovieId = dto.MovieId,
                ScreenId = dto.ScreenId,
                ShowDateTime = dto.ShowDateTime,
                TicketPrice = dto.TicketPrice
            };

            await _showRepository.AddAsync(show);
            await _showRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = show.Id },
                ApiResponse<Show>.SuccessResponse(show, "Show created successfully"));
        }
    }
}