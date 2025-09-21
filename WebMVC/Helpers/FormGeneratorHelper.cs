using Microsoft.AspNetCore.Mvc.ModelBinding;
using WebMVC.Models;

namespace WebMVC.Helpers;

public static class FormGeneratorHelper
{
    public static bool IsSimpleType(this Type type)
    {
        return type.IsPrimitive
            || type == typeof(string)
            || type == typeof(decimal)
            || type == typeof(DateTime);
    }

    public static string PropNameToHumanFriendlyFormat(string propName)
    {
        return propName
            .Aggregate("", (acc, val) => char.IsUpper(val) ? acc + " " + val : acc + val)
            .TrimStart();
    }

    public static ErrorMessageViewModel ConvertErrorsToViewModel(
        this ModelStateDictionary modelState
    )
    {
        return new ErrorMessageViewModel()
        {
            Title = "Invalid data received.",
            Description = string.Join(
                "\n",
                modelState.Values.SelectMany(v => v.Errors.Select(b => b.ErrorMessage))
            ),
        };
    }
}
