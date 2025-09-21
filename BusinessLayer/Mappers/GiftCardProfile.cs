using AutoMapper;
using BusinessLayer.DTOs.GiftCardDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class GiftCardProfile : Profile
{
    public GiftCardProfile()
    {
        CreateMap<GiftCard, ResponseGiftCardDto>();
        CreateMap<GiftCard, UpdateGiftCardDto>();
        CreateMap<AddGiftCardDto, GiftCard>()
            .ForMember(dest => dest.Codes, opt => opt.MapFrom(_ => new List<GiftCardCode>()));
        CreateMap<UpdateGiftCardDto, GiftCard>();
    }
}
