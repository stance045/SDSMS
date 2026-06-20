using FluentValidation;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Models;
using System.Net;
using System.Text.Json;

namespace SchoolMS.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (Exception ex) { await HandleAsync(ctx, ex); }
    }

    private async Task HandleAsync(HttpContext ctx, Exception ex)
    {
        _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

        var (status, message, errors) = ex switch
        {
            ValidationException ve => (HttpStatusCode.BadRequest, "Validation failed", ve.Errors.Select(e => e.ErrorMessage)),
            NotFoundException nfe => (HttpStatusCode.NotFound, nfe.Message, Enumerable.Empty<string>()),
            UnauthorizedAccessException ue => (HttpStatusCode.Unauthorized, ue.Message, Enumerable.Empty<string>()),
            ForbiddenAccessException => (HttpStatusCode.Forbidden, "Forbidden", Enumerable.Empty<string>()),
            InvalidOperationException ioe => (HttpStatusCode.BadRequest, ioe.Message, Enumerable.Empty<string>()),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", Enumerable.Empty<string>())
        };

        ctx.Response.StatusCode = (int)status;
        ctx.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(message, errors);
        await ctx.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
