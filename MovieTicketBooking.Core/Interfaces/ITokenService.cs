using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.Core.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user, IList<string> roles);
    }
}