namespace BusinessLayer.DTOs.BookDTOs;

public class GetManyBooksDto : PageableRequest
{
    public int PriceFrom { get; set; } = 0;
    public int PriceTo { get; set; } = int.MaxValue;
    public int? PublisherId { get; set; }
    public List<int>? GenreIds { get; set; }
    public List<int>? AuthorIds { get; set; }
}
