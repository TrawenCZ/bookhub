namespace WebMVC.Models;

public class AuthorViewModel
{
    public string? Name { get; set; }
    public IEnumerable<BookSimpleViewModel>? BooksWritten { get; set; }
}
