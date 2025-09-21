namespace BusinessLayer.DTOs.UserDTOs;

public class GetManyUsersDto : PageableRequest
{
    public string? Username { get; set; }
}
