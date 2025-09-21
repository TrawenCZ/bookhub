using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccessLayer.Enums;

namespace DataAccessLayer.Entities;

public class Order : BaseEntity
{
    public decimal TotalPrice { get; set; }

    public virtual List<OrderItem>? OrderItems { get; set; }

    [Required]
    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; }

    public int UserId { get; set; }

    public OrderStatus Status { get; set; }

    public virtual List<GiftCardCode> RedeemedGiftCardCodes { get; set; } = [];
}
