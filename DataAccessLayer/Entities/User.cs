using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccessLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Entities;

[Index(nameof(Username), IsUnique = true)]
public class User : BaseEntity
{
    [Required]
    public string Username { get; set; }

    [Required]
    public Role Role { get; set; } = Role.User;

    [ForeignKey(nameof(ProfilePhotoId))]
    public virtual Image? ProfilePhoto { get; set; }

    public int? ProfilePhotoId { get; set; }

    public virtual IEnumerable<Book>? WishlistedBooks { get; set; }

    public virtual IEnumerable<Rating>? Ratings { get; set; }

    public virtual IEnumerable<Order>? Orders { get; set; }
    public virtual List<Book>? CartItems { get; set; }
    public virtual List<GiftCardCode> AppliedGiftCardCodes { get; set; }
}
