using WebMVC.Models;

namespace WebMVC.Helpers;

public static class MessageResponseHelper
{
    public static ErrorMessageViewModel EntityNotFound(string entityName)
    {
        return new ErrorMessageViewModel()
        {
            Title = $"{entityName} not found",
            Description = $"Specified {entityName} was not found.",
        };
    }
}
