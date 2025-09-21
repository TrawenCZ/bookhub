using AutoMapper;
using BusinessLayer.DTOs.AuthorDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class AuthorProfile : Profile
{
    public AuthorProfile()
    {
        CreateMap<AddAuthorDto, Author>();
        CreateMap<Author, UpdateAuthorDto>();
        CreateMap<Author, ResponseAuthorDto>();
        CreateMap<UpdateAuthorDto, Author>();
        CreateMap<Author, ResponseDetailedAuthorDto>();
    }
}
