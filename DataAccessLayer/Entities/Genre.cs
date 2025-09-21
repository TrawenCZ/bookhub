using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Interfaces;

namespace DataAccessLayer.Entities;

public class Genre : BaseEntity, INamed
{
    [Required]
    public string Name { get; set; }
}
