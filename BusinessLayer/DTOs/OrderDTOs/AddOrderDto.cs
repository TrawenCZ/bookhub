namespace BusinessLayer.DTOs.OrderDTOs;

public class AddOrderDto
{
    public int UserId { get; set; }
    public List<int> GiftCardCodeIds { get; set; } = [];
}
