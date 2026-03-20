namespace ModularApp.WebApi.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path;

        Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] {method} {path}");

        await _next(context);

        Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] {method} {path} -> {context.Response.StatusCode}");
    }
}
