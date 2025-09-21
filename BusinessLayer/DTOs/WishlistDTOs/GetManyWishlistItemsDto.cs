namespace BusinessLayer.DTOs.WishlistDTOs;

public class GetManyWishlistItemsDto : PageableRequest
{
    public int? UserId { get; set; }
}
