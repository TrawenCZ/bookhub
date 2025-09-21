namespace BusinessLayer.DTOs.GiftCardDTOs;

public class UpdateGiftCardDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal? Value { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidUntil { get; set; }
}
