using Microsoft.AspNetCore.Builder;

namespace Shared.Commom;

public static class RequestloggingExtension
{
    public static IApplicationBuilder UseRequestLoggingMiddleware( this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestLoggingMiddleware>();
    }
}
