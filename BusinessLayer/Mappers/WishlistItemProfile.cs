using AutoMapper;
using BusinessLayer.DTOs.WishlistDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class WishlistItemProfile : Profile
{
    public WishlistItemProfile()
    {
        CreateMap<WishlistItem, ResponseWishlistItemDto>();
        CreateMap<AddWishlistItemDto, WishlistItem>();
    }
}
