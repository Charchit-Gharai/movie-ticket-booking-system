using AutoMapper;
using MovieTicketBooking.Core.DTOs.Movies;
using MovieTicketBooking.Core.DTOs.Shows;
using MovieTicketBooking.Core.Entities;

namespace MovieTicketBooking.API.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Movie, MovieDto>();
            CreateMap<CreateMovieDto, Movie>();

            CreateMap<Show, ShowDto>()
                .ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.Movie.Title))
                .ForMember(dest => dest.ScreenName, opt => opt.MapFrom(src => src.Screen.Name))
                .ForMember(dest => dest.TheatreName, opt => opt.MapFrom(src => src.Screen.Theatre.Name));
        }
    }
}