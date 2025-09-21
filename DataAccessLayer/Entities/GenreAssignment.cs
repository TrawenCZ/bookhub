namespace DataAccessLayer.Entities;

public class GenreAssignment : BaseEntity
{
    public int GenreId { get; set; }

    public int BookId { get; set; }

    public bool IsPrimary { get; set; } = false;
}
