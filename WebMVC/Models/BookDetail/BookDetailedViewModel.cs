using BusinessLayer.DTOs.AuthorDTOs;
using BusinessLayer.DTOs.GenreDTOs;
using BusinessLayer.DTOs.ImageDTOs;
using BusinessLayer.DTOs.PublisherDTOs;

namespace WebMVC.Models.BookDetail;

public class BookDetailedViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Isbn { get; set; }
    public string Description { get; set; }
    public int Price { get; set; }
    public ResponsePublisherDto Publisher { get; set; }
    public List<ResponseQualityImageDto>? Images { get; set; }
    public List<ResponseAuthorDto>? Authors { get; set; }
    public List<ResponseGenreDto>? Genres { get; set; }
    public CarouselViewModel SimilarBooksCarousel { get; set; }
    public int? Rating { get; set; }
    public string? CssClass { get; set; }
    public bool IsWishlisted { get; set; }
}
