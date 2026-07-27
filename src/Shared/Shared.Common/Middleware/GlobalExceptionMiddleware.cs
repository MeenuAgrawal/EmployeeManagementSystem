using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Shared.Commom.Exceptions;
using Shared.Commom.Responses;

namespace Shared.Commom;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex.InnerException?.Message);
            System.Console.WriteLine(ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    public static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = new ApiResponse<string>();
        System.Console.WriteLine(exception.Message);
        switch(exception)
        {
            case NotFoundException:
            response.StatusCode = (int)HttpStatusCode.NotFound;
            break;
            case ForbiddenException:
            response.StatusCode = (int)HttpStatusCode.Forbidden;
            break;
            case UnauthorizedAccessException:
            response.StatusCode = (int)HttpStatusCode.Unauthorized;
            break;
            case BadRequestException:
            response.StatusCode = (int)HttpStatusCode.BadRequest;
            break;
            case ConflictException:
            response.StatusCode = (int)HttpStatusCode.Conflict;
            break;
            default:
            response.StatusCode = (int)HttpStatusCode.InternalServerError;
            break;
        }
        response.Message = exception.Message;
        context.Response.StatusCode = response.StatusCode;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
}
