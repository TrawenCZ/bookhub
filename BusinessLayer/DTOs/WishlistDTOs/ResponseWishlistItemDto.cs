using BusinessLayer.DTOs.BookDTOs;

namespace BusinessLayer.DTOs.WishlistDTOs;

public class ResponseWishlistItemDto
{
    public int Id { get; set; }
    public ResponseBookDto Book { get; set; }
}
