using BusinessLayer.DTOs.ImageDTOs;

namespace BusinessLayer.DTOs.AuthorDTOs;

public class ResponseAuthorDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Name { get; set; }
    public ResponseImageDto? ProfilePhoto { get; set; }
}
