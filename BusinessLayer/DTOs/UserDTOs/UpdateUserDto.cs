namespace BusinessLayer.DTOs.UserDTOs;

public class UpdateUserDto
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public int? ProfilePhotoId { get; set; }
}
