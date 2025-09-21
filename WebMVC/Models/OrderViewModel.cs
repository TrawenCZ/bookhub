namespace WebMVC.Models;

public class OrderViewModel
{
    public List<BookSimpleViewModel> Items { get; set; }
    public string CreatedAt { get; set; }
}
