using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Entities;

public class GiftCard : BaseEntity
{
    [Required]
    public string Name { get; set; }

    [Required]
    public decimal Value { get; set; }

    [Required]
    public virtual IEnumerable<GiftCardCode> Codes { get; set; }

    public bool AllCodesUsed => Codes.All(code => code.IsRedeemed);

    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidUntil { get; set; }
}
