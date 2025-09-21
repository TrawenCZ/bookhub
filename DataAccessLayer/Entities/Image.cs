using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Entities;

public class Image : BaseEntity
{
    public string FilePath { get; set; }
    public string? Alt { get; set; }

    [ForeignKey(nameof(BookId))]
    public virtual Book? Book { get; set; }

    public int? BookId { get; set; }
}
