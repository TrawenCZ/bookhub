using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.DTOs.UserDTOs;

namespace BusinessLayer.DTOs.RatingDTOs;

public class ResponseRatingDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public int StarRating { get; set; }
    public ResponseUserDto User { get; set; }
    public ResponseBookDto Book { get; set; }
}
