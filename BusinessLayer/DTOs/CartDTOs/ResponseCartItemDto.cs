namespace BusinessLayer.DTOs.CartDTOs;

public class ResponseCartItemDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public decimal Price { get; set; }
    public string ImageFilePath { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
}
