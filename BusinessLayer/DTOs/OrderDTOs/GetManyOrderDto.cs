namespace BusinessLayer.DTOs.OrderDTOs;

public class GetManyOrderDto : PageableRequest
{
    public int UserId { get; set; }
    public int TotalPriceFrom { get; set; } = 0;
    public int TotalPriceTo { get; set; } = int.MaxValue;
    public int? IncludesItemId { get; set; }
}
