using AutoMapper;
using BusinessLayer.DTOs.SearchDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class SearchProfile : Profile
{
    public SearchProfile()
    {
        CreateMap<Book, SearchResultItemDto>();
        CreateMap<Genre, SearchResultItemDto>();
        CreateMap<Author, SearchResultItemDto>();
        CreateMap<Publisher, SearchResultItemDto>();
    }
}
