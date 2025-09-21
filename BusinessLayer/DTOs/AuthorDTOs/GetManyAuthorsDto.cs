namespace BusinessLayer.DTOs.AuthorDTOs;

public class GetManyAuthorsDto : PageableRequest
{
    public List<int>? BookIds { get; set; }
}
