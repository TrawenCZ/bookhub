using BusinessLayer.DTOs.CartDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface ICartService
{
    Task<List<ResponseCartItemDto>?> GetCartItemsByUserIdAsync(int userId);
    Task<ResponseCartItemDto?> AddCartItemAsync(AddCartItemDto addCartItemDto);
    Task<ResponseCartItemDto?> RemoveCartItemAsync(RemoveCartItemDto removeCartItemDto);
    Task DeleteCartItemsByUserIdAsync(int userId);
}
