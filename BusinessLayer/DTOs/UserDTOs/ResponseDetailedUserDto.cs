using BusinessLayer.DTOs.BookDTOs;

namespace BusinessLayer.DTOs.UserDTOs;

public class ResponseDetailedUserDto : ResponseUserDto
{
    public List<ResponseBookDto>? WishlistedBooks { get; set; }
}
