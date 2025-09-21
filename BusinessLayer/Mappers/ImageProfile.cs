using AutoMapper;
using BusinessLayer.DTOs.ImageDTOs;
using DataAccessLayer.Entities;
using Infrastructure.Models;

namespace BusinessLayer.Mappers;

public class ImageProfile : Profile
{
    public ImageProfile()
    {
        CreateMap<Image, ResponseImageDto>()
            .ForMember(i => i.FilePath, opt => opt.MapFrom(src => src.FilePath + "?quality=50"));
        CreateMap<Image, ResponseQualityImageDto>();
        CreateMap<Image, ImageWithData>();
    }
}
