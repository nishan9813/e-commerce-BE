using ECommerce.Api.Shared.Errors;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Configuration;

internal static class ErrorHandlingConfig
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = ValidationError;
        });
    }

    public static void Configure(WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages(context =>
        {
            var http = context.HttpContext;
            var response = ApiErrorResponse<object>.Create(http.Response.StatusCode);
            return http.Response.WriteAsJsonAsync(response, http.RequestAborted);
        });
    }

    private static IActionResult ValidationError(ActionContext context)
    {
        const int statusCode = StatusCodes.Status400BadRequest;
        var errors = context.ModelState
            .Where(field => field.Value is { Errors.Count: > 0 })
            .ToDictionary(field => field.Key, field => field.Value!.Errors
                .Select(error => string.IsNullOrEmpty(error.ErrorMessage) ? "The value is invalid." : error.ErrorMessage)
                .ToArray());

        var response = ApiErrorResponse<IReadOnlyDictionary<string, string[]>>.Create(
            statusCode, "Request validation failed.", errors);
        return new JsonResult(response) { StatusCode = statusCode };
    }
}
