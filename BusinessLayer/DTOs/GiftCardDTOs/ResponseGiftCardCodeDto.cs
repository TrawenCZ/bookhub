namespace BusinessLayer.DTOs.GiftCardDTOs;

public class ResponseGiftCardCodeDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Code { get; set; }
    public int GiftCardId { get; set; }
    public decimal Value { get; set; }
    public bool IsRedeemed { get; set; }
    public bool IsValid { get; set; }
}
