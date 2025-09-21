using BusinessLayer.DTOs.AuthorDTOs;
using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.DTOs.GenreDTOs;
using BusinessLayer.DTOs.PublisherDTOs;

namespace BusinessLayer.DTOs.SearchDTOs;

public class ResponseDetailedSearchResultDto
{
    public string Value { get; set; }
    public int Page { get; set; }
    public List<ResponseBookDto> Books { get; set; }
    public List<ResponseGenreDto> Genres { get; set; }
    public List<ResponseAuthorDto> Authors { get; set; }
    public List<ResponsePublisherDto> Publishers { get; set; }
}
