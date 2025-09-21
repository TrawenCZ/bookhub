using AutoMapper;
using BusinessLayer.DTOs.GenreDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class GenreProfile : Profile
{
    public GenreProfile()
    {
        CreateMap<Genre, ResponseGenreDto>();
        CreateMap<Genre, UpdateGenreDto>();
        CreateMap<AddGenreDto, Genre>();
        CreateMap<UpdateGenreDto, Genre>();
    }
}
