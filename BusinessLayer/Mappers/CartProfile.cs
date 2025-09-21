using AutoMapper;
using BusinessLayer.DTOs.CartDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class CartProfile : Profile
{
    public CartProfile()
    {
        CreateMap<CartItem, ResponseCartItemDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Book.Name))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Book.Price))
            .ForMember(
                dest => dest.ImageFilePath,
                opt =>
                    opt.MapFrom(src =>
                        src.Book.Images != null ? src.Book.Images.First().FilePath : null
                    )
            );
    }
}
