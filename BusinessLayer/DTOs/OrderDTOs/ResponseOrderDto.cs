using BusinessLayer.DTOs.UserDTOs;
using DataAccessLayer.Enums;

namespace BusinessLayer.DTOs.OrderDTOs;

public class ResponseOrderDto
{
    public ResponseUserDto User { get; set; }
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalPrice { get; set; }
    public List<ResponseOrderItemDto> OrderItems { get; set; } = [];
    public OrderStatus OrderStatus { get; set; }
}
