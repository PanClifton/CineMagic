using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Database.DataAccessLayer.Mappig;

public class MappingProfile : Profile
{
    public MappingProfile() 
    {
        CreateMap<MovieEntity, MovieDto>().ReverseMap();
        CreateMap<GenreEntity, GenreDto>().ReverseMap();
        CreateMap<UserEntity, UserDto>().ReverseMap();
        CreateMap<RentEntity, RentDto>().ReverseMap();
        CreateMap<RentItemEntity, RentItemDto>().ReverseMap();
    } 
}
