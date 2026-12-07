namespace ECommerce.Api.Configuration;

internal static class ApiConfig
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddControllers();
    }

    public static void Configure(WebApplication app)
    {
        app.UseExceptionHandler();
        app.MapControllers();
        app.MapHealthChecks("/health/ready");
    }
}
