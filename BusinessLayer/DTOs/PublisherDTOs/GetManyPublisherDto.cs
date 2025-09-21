namespace BusinessLayer.DTOs.PublisherDTOs;

public class GetManyPublishersDto : PageableRequest
{
    public List<int>? BookIds { get; set; }
}
