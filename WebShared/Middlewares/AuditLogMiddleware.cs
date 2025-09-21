using System.Text;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;

namespace WebShared.Middlewares;

public class AuditLogMiddleware
{
    private const string ControllerKey = "controller";
    private const string IdKey = "id";
    private readonly RequestDelegate _next;

    public AuditLogMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, BookHubDbContext dbContext)
    {
        await _next(context);
        var request = context.Request;

        request.RouteValues.TryGetValue(ControllerKey, out var controllerValue);
        var controllerName = (string)(controllerValue ?? string.Empty);
        var changedValue = await GetChangedValuesAsync(request).ConfigureAwait(false);
        var auditLog = new AuditLog
        {
            EntityName = controllerName,
            Action = request.Method,
            Timestamp = DateTime.UtcNow,
            Changes = changedValue,
            Username = context.User.Identity?.Name ?? String.Empty,
        };
        dbContext.AuditLogs.Add(auditLog);
        await dbContext.SaveChangesAsync();
        Console.WriteLine(auditLog);
    }

    private static async Task<string> GetChangedValuesAsync(HttpRequest request)
    {
        var changedValue = string.Empty;
        switch (request.Method)
        {
            case "POST":
            case "PUT":
                changedValue = await ReadRequestBody(request, Encoding.UTF8).ConfigureAwait(false);
                break;
            case "DELETE":
                request.RouteValues.TryGetValue(IdKey, out var idValueObj);
                changedValue = (string?)idValueObj ?? string.Empty;
                break;
        }
        return changedValue;
    }

    private static async Task<string> ReadRequestBody(
        HttpRequest request,
        Encoding? encoding = null
    )
    {
        var oldPos = request.Body.Position;
        request.Body.Position = 0;
        var reader = new StreamReader(request.Body, encoding ?? Encoding.UTF8);
        var requestBody = await reader.ReadToEndAsync().ConfigureAwait(false);
        request.Body.Position = oldPos;
        return requestBody;
    }
}
