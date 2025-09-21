using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Entities;

public abstract class BookItem : BaseEntity
{
    [Required]
    public int BookId { get; set; }

    [Required]
    [ForeignKey(nameof(BookId))]
    public virtual Book Book { get; set; }

    [Required]
    public int Quantity { get; set; }
}
