namespace BusinessLayer.DTOs.ImageDTOs;

public class ResponseImageDto
{
    public int Id { get; set; }
    public string FilePath { get; set; }
    public string? Alt { get; set; }
    public DateTime CreatedAt { get; set; }
}
