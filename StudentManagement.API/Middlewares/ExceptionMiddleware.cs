using System.Net;
using System.Text.Json;
using FluentValidation;
using StudentManagement.Domain.Common;

namespace StudentManagement.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .Select(e => e.ErrorMessage)
                .ToList();

            await HandleException(context, string.Join(" | ", errors), HttpStatusCode.BadRequest);
        }
        catch (DomainException ex)
        {
            await HandleException(context, ex.Message, HttpStatusCode.BadRequest);
        }
        catch (Exception)
        {
            await HandleException(context, "Internal server error", HttpStatusCode.InternalServerError);
        }
    }

    private static async Task HandleException(HttpContext context, string message, HttpStatusCode statusCode)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var result = new
        {
            succeeded = false,
            error = message
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(result));
    }
}