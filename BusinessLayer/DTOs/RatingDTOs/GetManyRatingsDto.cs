namespace BusinessLayer.DTOs.RatingDTOs;

public class GetManyRatingsDto : PageableRequest
{
    public int RatingFrom { get; set; } = 0;
    public int RatingTo { get; set; } = 5;
}
