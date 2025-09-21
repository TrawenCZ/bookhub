using AutoMapper;
using BusinessLayer.DTOs.RatingDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class RatingProfile : Profile
{
    public RatingProfile()
    {
        CreateMap<Rating, ResponseRatingDto>();
        CreateMap<AddRatingDto, Rating>()
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => new User { Id = src.UserId }))
            .ForMember(dest => dest.Book, opt => opt.MapFrom(src => new Book { Id = src.BookId }));
    }
}
