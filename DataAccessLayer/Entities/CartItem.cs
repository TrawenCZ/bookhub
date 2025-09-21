using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Entities;

public class CartItem : BookItem
{
    [Required]
    public int UserId { get; set; }
}
