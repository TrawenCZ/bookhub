using BusinessLayer.DTOs.BookDTOs;

namespace BusinessLayer.DTOs.PublisherDTOs;

public class ResponseDetailedPublisherDto : ResponsePublisherDto
{
    public List<ResponseBookDto>? BooksPublished { get; set; }
}
