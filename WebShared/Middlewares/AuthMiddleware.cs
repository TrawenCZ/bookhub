using System.Net;

namespace WebShared.Middlewares;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ConfigurationManager _configuration;

    public AuthMiddleware(RequestDelegate next, ConfigurationManager configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task Invoke(HttpContext context)
    {
        if (
            !context.Request.Headers.TryGetValue("Authorization", out var bearerToken)
            || bearerToken
                != $"Bearer {_configuration.GetSection("Auth").GetValue<string>("Token")}"
        )
        {
            await ReturnUnauthorizedResponse(context);
            return;
        }

        await _next(context);
    }

    private async Task ReturnUnauthorizedResponse(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        await context.Response.StartAsync();
    }
}
