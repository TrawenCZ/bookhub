using BusinessLayer.DTOs.CartDTOs;
using BusinessLayer.DTOs.GiftCardDTOs;

namespace WebMVC.Models.Cart;

public class CartViewModel
{
    public decimal Subtotal { get; set; }
    public List<ResponseCartItemDto> CartItems { get; set; } = [];

    public List<ResponseGiftCardCodeDto> AppliedGiftCardCodes { get; set; } = [];
}
