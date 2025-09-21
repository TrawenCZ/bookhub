using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.DTOs.CartDTOs;
using BusinessLayer.DTOs.OrderDTOs;
using DataAccessLayer.Entities;
using Mapster;
using WebMVC.Models;
using WebMVC.Models.Account;
using WebMVC.Models.BookDetail;

namespace WebMVC;

public static class MapsterConfig
{
    public static void RegisterMapsterConfiguration(this IServiceCollection services)
    {
        TypeAdapterConfig<ResponseBookDto, BookSimpleViewModel>.NewConfig();
        TypeAdapterConfig<ResponseDetailedBookDto, BookDetailedViewModel>.NewConfig();
        TypeAdapterConfig<LocalIdentityUser, UserProfileViewModel>.NewConfig();
        TypeAdapterConfig<ResponseOrderItemDto, ResponseCartItemDto>
            .NewConfig()
            .Map(dest => dest.BookId, src => src.Book.Id)
            .Map(
                dest => dest.ImageFilePath,
                src => src.Book.Image != null ? src.Book.Image.FilePath : null
            )
            .Map(dest => dest.Name, src => src.Book.Name)
            .Map(dest => dest.Price, src => src.Book.Price);
    }
}
