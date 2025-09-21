namespace BusinessLayer.DTOs.GiftCardDTOs;

public class ResponseGiftCardDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal Value { get; set; }
    public IEnumerable<ResponseGiftCardCodeDto> Codes { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidUntil { get; set; }
}
