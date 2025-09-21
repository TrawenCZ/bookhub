namespace WebMVC.Models;

public class CarouselViewModel
{
    public string Title { get; set; }
    public string? CssClass { get; set; }
    public List<BookSimpleViewModel> Books { get; set; }
}
