using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Ceppec.Web.Api.Middleware;

public class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string HeaderName = "Correlation-Id";

    public Task Invoke(HttpContext context)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault() ?? context.TraceIdentifier;
        if (!context.Request.Headers.ContainsKey(HeaderName))
            context.Request.Headers.Append(HeaderName, correlationId);

        context.Response.OnStarting(() =>
        {
            if (!context.Response.Headers.ContainsKey(HeaderName))
                context.Response.Headers.Append(HeaderName, correlationId);
            return Task.CompletedTask;
        });

        return next(context);
    }
}
