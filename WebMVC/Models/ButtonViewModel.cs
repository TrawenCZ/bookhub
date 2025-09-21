using Microsoft.AspNetCore.Html;

namespace WebMVC.Models;

public class ButtonViewModel
{
    public string? Text { get; set; }
    public string? CssClass { get; set; }
    public string? TextCssClass { get; set; }
    public string? AspArea { get; set; }
    public string? AspController { get; set; }
    public string? AspAction { get; set; }
    public string? AspRouteId { get; set; }
    public IHtmlContent? Icon { get; set; }
}
