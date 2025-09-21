using BusinessLayer.DTOs.WishlistDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IWishlistService
{
    Task<IEnumerable<ResponseWishlistItemDto>> GetAllAsync(
        GetManyWishlistItemsDto getManyWishlistItemsDto
    );
    Task<ResponseWishlistItemDto> AddWishlistItemAsync(AddWishlistItemDto addWishlistItemDto);
    Task<ResponseWishlistItemDto?> GetWishlistItemByIdAsync(int id);
    Task<ResponseWishlistItemDto?> DeleteWishlistItemByIdAsync(int id);
    Task<ResponseWishlistItemDto?> DeleteWishlistItemAsync(int userId, int bookId);
    Task<bool> IsWishlistedAsync(int userId, int bookId);
}
