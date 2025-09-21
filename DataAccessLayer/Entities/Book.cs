using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Entities;

[Index(nameof(Isbn), IsUnique = true)]
public class Book : BaseEntity, INamed
{
    [Required]
    public string Isbn { get; set; }

    [Required]
    public string Name { get; set; }

    public string? Description { get; set; }

    [Required]
    public decimal Price { get; set; }

    [Required]
    [ForeignKey(nameof(PublisherId))]
    public virtual Publisher Publisher { get; set; }

    public int PublisherId { get; set; }

    public virtual IEnumerable<Image>? Images { get; set; }

    public virtual IEnumerable<Author>? Authors { get; set; }

    public virtual IEnumerable<Genre>? Genres { get; set; }

    public virtual IEnumerable<Rating>? Ratings { get; set; }
}
