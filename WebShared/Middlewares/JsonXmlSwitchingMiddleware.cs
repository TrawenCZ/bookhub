using System.Text;
using Newtonsoft.Json;

namespace WebShared.Middlewares;

public class JsonXmlSwitchingMiddleware
{
    private readonly RequestDelegate _next;

    public JsonXmlSwitchingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Request.Headers.Accept.ToString().Equals("application/xml"))
        {
            await HandleXmlResponse(context);
        }
        else
        {
            await _next(context);
        }
    }

    private async Task HandleXmlResponse(HttpContext context)
    {
        var originalResponseBody = context.Response.Body;

        try
        {
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            responseBody.Seek(0, SeekOrigin.Begin);
            var jsonResponse = await new StreamReader(responseBody).ReadToEndAsync();

            if (ShouldTransformResponseToJson(context, jsonResponse))
            {
                var transformedResponse = TransformJsonToXml(jsonResponse);
                if (transformedResponse != null)
                {
                    context.Response.ContentType = "application/xml";
                    context.Response.ContentLength = Encoding.UTF8.GetByteCount(
                        transformedResponse
                    );
                    await originalResponseBody.WriteAsync(
                        Encoding.UTF8.GetBytes(transformedResponse)
                    );
                    return;
                }
            }

            // Write the original JSON response if no transformation occurred
            await originalResponseBody.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
        }
        finally
        {
            context.Response.Body = originalResponseBody;
        }
    }

    private static bool ShouldTransformResponseToJson(HttpContext context, string response)
    {
        return context.Response.StatusCode is 200 or 201 && IsJson(response);
    }

    private static string? TransformJsonToXml(string jsonResponse)
    {
        if (jsonResponse.Trim().StartsWith("["))
        {
            jsonResponse = $"{{\"item\":{jsonResponse}}}";
        }

        var xmlNode = JsonConvert.DeserializeXmlNode(jsonResponse, "root");
        return xmlNode?.OuterXml;
    }

    private static bool IsJson(string content)
    {
        content = content.Trim();
        return (content.StartsWith("{") && content.EndsWith("}"))
            || (content.StartsWith("[") && content.EndsWith("]"));
    }
}
