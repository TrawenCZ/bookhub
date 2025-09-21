using AutoMapper;
using BusinessLayer.DTOs.PublisherDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class PublisherProfile : Profile
{
    public PublisherProfile()
    {
        CreateMap<AddPublisherDto, Publisher>();
        CreateMap<Publisher, UpdatePublisherDto>();
        CreateMap<Publisher, ResponsePublisherDto>();
        CreateMap<UpdatePublisherDto, Publisher>();
        CreateMap<Publisher, ResponseDetailedPublisherDto>();
    }
}
