using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Entities;

[Index(nameof(Code), IsUnique = true)]
public class GiftCardCode : BaseEntity
{
    [Required]
    public string Code { get; set; }

    public bool IsRedeemed => RedeemedAtOrderId != null;

    [ForeignKey(nameof(RedeemedAtOrderId))]
    public virtual Order? RedeemedAtOrder { get; set; }

    public int? RedeemedAtOrderId { get; set; }

    [Required]
    [ForeignKey(nameof(GiftCardId))]
    public virtual GiftCard GiftCard { get; set; }

    public int GiftCardId { get; set; }

    public virtual List<User>? AppliedBy { get; set; }
}
