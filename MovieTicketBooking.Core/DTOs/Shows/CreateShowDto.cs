using System.ComponentModel.DataAnnotations;

namespace MovieTicketBooking.Core.DTOs.Shows
{
    public class CreateShowDto
    {
        [Required] public int MovieId { get; set; }
        [Required] public int ScreenId { get; set; }
        [Required] public DateTime ShowDateTime { get; set; }
        [Range(1, 100000)] public decimal TicketPrice { get; set; }
    }
}