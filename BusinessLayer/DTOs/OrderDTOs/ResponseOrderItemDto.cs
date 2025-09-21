using BusinessLayer.DTOs.BookDTOs;

namespace BusinessLayer.DTOs.OrderDTOs;

public class ResponseOrderItemDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public ResponseBookDto Book { get; set; }
}
