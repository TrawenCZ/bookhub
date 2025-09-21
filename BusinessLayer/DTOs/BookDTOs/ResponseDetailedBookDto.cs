using BusinessLayer.DTOs.AuthorDTOs;
using BusinessLayer.DTOs.GenreDTOs;
using BusinessLayer.DTOs.ImageDTOs;
using BusinessLayer.DTOs.PublisherDTOs;

namespace BusinessLayer.DTOs.BookDTOs;

public class ResponseDetailedBookDto : ResponseBookDto
{
    public string Isbn { get; set; }
    public ResponsePublisherDto Publisher { get; set; }
    public List<ResponseQualityImageDto>? Images { get; set; }
    public List<ResponseAuthorDto>? Authors { get; set; }
    public List<ResponseGenreDto>? Genres { get; set; }
}
