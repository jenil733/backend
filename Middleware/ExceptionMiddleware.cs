using System.Net;
using FluentValidation;
using KrishIndustriesApi.DTOs;

namespace KrishIndustriesApi.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> log)
{
    public async Task InvokeAsync(HttpContext c)
    {
        try
        {
            await next(c);
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unhandled error for {Path}", c.Request.Path);
            c.Response.ContentType = "application/json";
            c.Response.StatusCode = ex switch
            {
                ValidationException or ArgumentException => 400,
                KeyNotFoundException => 404,
                UnauthorizedAccessException => 401,
                _ => 500,
            };
            var errors = ex is ValidationException ve
                ? ve.Errors.Select(x => new { x.PropertyName, x.ErrorMessage })
                : null;
            await c.Response.WriteAsJsonAsync(
                new ApiResponse(
                    false,
                    ex is ValidationException ? "Validation Failed" : ex.Message,
                    null,
                    errors
                )
            );
        }
    }
}
