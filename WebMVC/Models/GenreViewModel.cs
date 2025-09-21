namespace WebMVC.Models;

public class GenreViewModel
{
    public string? Name { get; set; }
    public IEnumerable<BookSimpleViewModel>? Books { get; set; }
}
