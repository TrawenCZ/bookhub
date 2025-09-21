using Microsoft.AspNetCore.Razor.TagHelpers;

namespace WebMVC.TagHelpers;

[HtmlTargetElement("typography")]
public class TypographyTagHelper : TagHelper
{
    public string ClassName { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        if (!string.IsNullOrWhiteSpace(ClassName))
        {
            output.Attributes.SetAttribute("class", ClassName);
        }
    }
}
