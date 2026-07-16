using Microsoft.AspNetCore.Builder;

namespace Shared.Commom.Extenstions;

public static class ExceptionExtension
{
    public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}

