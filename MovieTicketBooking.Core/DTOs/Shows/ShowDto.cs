using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBooking.Core.DTOs.Shows
{
    public class ShowDto
    {
        public int Id { get; set; }
        public DateTime ShowDateTime { get; set; }
        public decimal TicketPrice { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public int ScreenId { get; set; }
        public string ScreenName { get; set; } = string.Empty;
        public string TheatreName { get; set; } = string.Empty;
    }
}