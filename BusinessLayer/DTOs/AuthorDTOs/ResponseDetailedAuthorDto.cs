using BusinessLayer.DTOs.BookDTOs;

namespace BusinessLayer.DTOs.AuthorDTOs;

public class ResponseDetailedAuthorDto : ResponseAuthorDto
{
    public IEnumerable<ResponseBookDto>? BooksWritten { get; set; }
}
