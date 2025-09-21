using BusinessLayer.DTOs.BookDTOs;

namespace WebMVC.Models;

public class BookSimpleViewModel : ResponseBookDto
{
    public string? CssClass { get; set; }
}
