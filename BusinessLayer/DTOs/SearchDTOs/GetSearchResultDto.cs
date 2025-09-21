namespace BusinessLayer.DTOs.SearchDTOs;

public class GetSearchResultDto : PageableRequest
{
    public string Value { get; set; }
}
