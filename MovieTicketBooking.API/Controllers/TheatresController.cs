using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTicketBooking.Core.DTOs.Common;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;

namespace MovieTicketBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TheatresController : ControllerBase
    {
        private readonly IGenericRepository<Theatre> _theatreRepository;
        public TheatresController(IGenericRepository<Theatre> theatreRepository) =>
            _theatreRepository = theatreRepository;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<Theatre>>>> GetAll()
        {
            var theatres = await _theatreRepository.GetAllAsync();
            return Ok(ApiResponse<IReadOnlyList<Theatre>>.SuccessResponse(theatres));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<Theatre>>> GetById(int id)
        {
            var theatre = await _theatreRepository.GetByIdAsync(id);
            if (theatre is null)
                return NotFound(ApiResponse<Theatre>.FailResponse("Theatre not found."));

            return Ok(ApiResponse<Theatre>.SuccessResponse(theatre));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<Theatre>>> Create(Theatre theatre)
        {
            await _theatreRepository.AddAsync(theatre);
            await _theatreRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = theatre.Id },
                ApiResponse<Theatre>.SuccessResponse(theatre, "Theatre created successfully"));
        }
    }
}