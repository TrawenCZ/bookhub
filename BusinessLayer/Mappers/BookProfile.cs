using AutoMapper;
using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.Mappers.Utils;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class BookProfile : Profile
{
    public BookProfile()
    {
        CreateMap<AddBookDto, Book>()
            .IdListToIdObjectList(dest => dest.Genres, src => src.GenreIds)
            .IdListToIdObjectList(dest => dest.Authors, src => src.AuthorIds)
            .IdListToIdObjectList(dest => dest.Images, src => src.ImageIds);
        CreateMap<Book, ResponseBookDto>()
            .ForMember(
                b => b.Image,
                opt => opt.MapFrom(src => src.Images != null ? src.Images.FirstOrDefault() : null)
            );
        CreateMap<Book, UpdateBookDto>()
            .IdObjectListToIdList(dest => dest.GenreIds, src => src.Genres)
            .IdObjectListToIdList(dest => dest.AuthorIds, src => src.Authors)
            .IdObjectListToIdList(dest => dest.ImageIds, src => src.Images);
        CreateMap<Book, ResponseDetailedBookDto>();
        CreateMap<UpdateBookDto, Book>()
            .IdListToIdObjectList(dest => dest.Genres, src => src.GenreIds)
            .IdListToIdObjectList(dest => dest.Authors, src => src.AuthorIds)
            .IdListToIdObjectList(dest => dest.Images, src => src.ImageIds);
    }
}
