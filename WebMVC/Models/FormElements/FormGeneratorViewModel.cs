namespace WebMVC.Models.FormElements;

public class FormGeneratorViewModel
{
    public Type EntityType { get; set; }
    public object? PrefillValues { get; set; } = null;
    public string Action { get; set; }
    public string FormTitle { get; set; }
}
