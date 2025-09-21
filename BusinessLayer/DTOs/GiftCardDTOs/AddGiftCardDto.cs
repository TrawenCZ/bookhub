namespace BusinessLayer.DTOs.GiftCardDTOs;

public class AddGiftCardDto
{
    public string Name { get; set; }
    public decimal Value { get; set; }
    public int CountOfCodes { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidUntil { get; set; }
}
