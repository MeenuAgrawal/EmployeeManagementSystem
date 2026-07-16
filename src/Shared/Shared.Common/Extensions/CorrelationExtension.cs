using Microsoft.AspNetCore.Builder;

namespace Shared.Commom;

public static class CorrelationExtension
{
    public static IApplicationBuilder UseCorrelationMiddleware( this IApplicationBuilder app)
    {
        return app.UseMiddleware<CorrelationMiddleware>();
    }
}
