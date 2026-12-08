namespace ECommerce.Api.Configuration;

internal static class ApiConfig
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddControllers();
        ErrorHandlingConfig.AddServices(services);
    }

    public static void Configure(WebApplication app)
    {
        ErrorHandlingConfig.Configure(app);
        app.MapControllers();
        app.MapHealthChecks("/health/ready");
    }
}
