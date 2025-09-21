namespace BusinessLayer.DTOs.SearchDTOs;

public class ResponseSearchResultDto
{
    public List<SearchResultItemDto> Books { get; set; }
    public List<SearchResultItemDto> Genres { get; set; }
    public List<SearchResultItemDto> Authors { get; set; }
    public List<SearchResultItemDto> Publishers { get; set; }
}
