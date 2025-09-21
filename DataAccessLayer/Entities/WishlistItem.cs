using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Entities;

public class WishlistItem : BaseEntity
{
    [Required]
    [ForeignKey(nameof(BookId))]
    public virtual Book Book { get; set; }

    public int BookId { get; set; }

    public int UserId { get; set; }
}
