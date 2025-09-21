using BusinessLayer.DTOs.GiftCardDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IGiftCardService
{
    // Gift cards
    Task<ResponseGiftCardDto> AddGiftCardAsync(AddGiftCardDto addGiftCardDto);
    Task<ResponseGiftCardDto?> UpdateGiftCardAsync(UpdateGiftCardDto updateGiftCardDto);
    Task<ResponseGiftCardDto?> GetGiftCardByIdAsync(int id);
    Task<T?> GetGiftCardByIdAsAsync<T>(int id);
    Task<ResponseGiftCardDto?> DeleteGiftCardByIdAsync(int id);

    // Gift card codes
    Task<ResponseGiftCardCodeDto?> GetGiftCardCodeByCode(string code);
    Task<bool> ApplyGiftCardCodeAsync(string giftCardCode, int userId);
    Task<bool> WithdrawGiftCardCodeAsync(int giftCardCodeId, int userId);
    Task<List<ResponseGiftCardCodeDto>> GetAppliedGiftCardCodesByUserIdAsync(int userId);
}
