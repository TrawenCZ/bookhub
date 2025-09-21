using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccessLayer.Interfaces;

namespace DataAccessLayer.Entities;

public class Publisher : BaseEntity, INamed
{
    [Required]
    public string Name { get; set; }

    [ForeignKey(nameof(ProfilePhotoId))]
    public virtual Image? ProfilePhoto { get; set; }

    public int ProfilePhotoId { get; set; }

    public virtual IEnumerable<Book>? BooksPublished { get; set; }
}
