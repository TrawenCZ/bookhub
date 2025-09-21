using AutoMapper;
using BusinessLayer.DTOs.GiftCardDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class GiftCardCodeProfile : Profile
{
    public GiftCardCodeProfile()
    {
        CreateMap<GiftCardCode, ResponseGiftCardCodeDto>()
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.GiftCard.Value))
            .ForMember(
                dest => dest.IsValid,
                opt =>
                    opt.MapFrom(src =>
                        src.GiftCard.ValidUntil == null
                        || src.GiftCard.ValidUntil >= DateTime.UtcNow
                    )
            );
    }
}
