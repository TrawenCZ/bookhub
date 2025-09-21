using BusinessLayer.DTOs.ImageDTOs;
using DataAccessLayer.Enums;

namespace BusinessLayer.DTOs.UserDTOs;

public class ResponseUserDto
{
    public ResponseImageDto? ProfilePhoto { get; set; }
    public Role Role { get; set; }
    public int Id { get; set; }
    public string Username { get; set; }
    public DateTime CreatedAt { get; set; }
}
