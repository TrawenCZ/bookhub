namespace BusinessLayer.DTOs.BookDTOs;

public class UpdateBookDto
{
    public int Id { get; set; }
    public string? Isbn { get; set; }
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? PublisherId { get; set; }
    public List<int>? ImageIds { get; set; }
    public List<int>? AuthorIds { get; set; }
    public List<int>? GenreIds { get; set; }
}
