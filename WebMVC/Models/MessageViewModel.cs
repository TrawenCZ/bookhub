namespace WebMVC.Models;

public class MessageViewModel
{
    public List<(string message, string ClassName)> MessagesWithClassNames { get; set; }
}
