using BusinessLayer.DTOs.WishlistDTOs;

namespace WebMVC.Models.Account;

public class WishlistViewModel
{
    public string UserName { get; set; }
    public List<ResponseWishlistItemDto> WishlistItems { get; set; }
}
