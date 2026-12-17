using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieTicketBooking.Core.DTOs.Auth;
using MovieTicketBooking.Core.DTOs.Common;
using MovieTicketBooking.Core.Entities;
using MovieTicketBooking.Core.Interfaces;

namespace MovieTicketBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(RegisterDto dto)
        {
            if (await _userManager.FindByEmailAsync(dto.Email) is not null)
                return BadRequest(ApiResponse<AuthResponseDto>.FailResponse("Email is already registered."));

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(ApiResponse<AuthResponseDto>.FailResponse(
                    "Registration failed.", result.Errors.Select(e => e.Description).ToList()));

            await _userManager.AddToRoleAsync(user, "Customer");

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);

            var response = new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                FullName = user.FullName,
                ExpiresAt = DateTime.UtcNow.AddMinutes(120)
            };

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(response, "Registered successfully"));
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null)
                return Unauthorized(ApiResponse<AuthResponseDto>.FailResponse("Invalid email or password."));

            var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!validPassword)
                return Unauthorized(ApiResponse<AuthResponseDto>.FailResponse("Invalid email or password."));

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);

            var response = new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                FullName = user.FullName,
                ExpiresAt = DateTime.UtcNow.AddMinutes(120)
            };

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(response, "Login successful"));
        }
    }
}