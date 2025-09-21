using DataAccessLayer.Enums;

namespace BusinessLayer.DTOs.OrderDTOs;

public class UpdateOrderDto
{
    public int Id { get; set; }
    public Dictionary<int, int>? OrderIdsWithQuantity { get; set; }
    public int? BuyerId { get; set; }
    public OrderStatus? Status { get; set; }
}
