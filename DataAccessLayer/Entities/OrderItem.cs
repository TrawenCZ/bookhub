using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Entities;

public class OrderItem : BookItem
{
    [Required]
    [ForeignKey(nameof(OrderId))]
    public virtual Order Order { get; set; }
    public int OrderId { get; set; }

    [Required]
    public decimal Price { get; set; }
}
