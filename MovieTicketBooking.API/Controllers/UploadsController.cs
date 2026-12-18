using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTicketBooking.Core.DTOs.Common;

namespace MovieTicketBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UploadsController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        public UploadsController(IWebHostEnvironment env) => _env = env;

        [HttpPost("poster")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<ActionResult<ApiResponse<string>>> UploadPoster(IFormFile file)
        {
            if (file is null || file.Length == 0)
                return BadRequest(ApiResponse<string>.FailResponse("No file uploaded."));

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return BadRequest(ApiResponse<string>.FailResponse("Only .jpg, .jpeg, .png, .webp files are allowed."));

            if (file.Length > MaxFileSizeBytes)
                return BadRequest(ApiResponse<string>.FailResponse("File size must not exceed 5MB."));

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "posters");
            Directory.CreateDirectory(uploadsFolder); // ensures it exists

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativeUrl = $"/uploads/posters/{fileName}";
            return Ok(ApiResponse<string>.SuccessResponse(relativeUrl, "Poster uploaded successfully"));
        }
    }
}