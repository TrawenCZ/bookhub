using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Entities;

public class Rating : BaseEntity
{
    [Required]
    [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5 stars")]
    public int StarRating { get; set; }

    [Required]
    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; }

    public int UserId { get; set; }

    [Required]
    [ForeignKey(nameof(BookId))]
    public virtual Book Book { get; set; }

    public int BookId { get; set; }
}
