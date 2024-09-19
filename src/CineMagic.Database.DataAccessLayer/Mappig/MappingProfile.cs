using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Database.DataAccessLayer.Mappig;

public class MappingProfile : Profile
{
    public MappingProfile() 
    {
        CreateMap<MovieEntity, MovieDto>()
            .ForMember(d => d.Id, o => o.MapFrom(source => source.Id))
            .ReverseMap();
        CreateMap<GenreEntity, GenreDto>().ReverseMap();
    } 
}
