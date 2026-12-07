namespace ECommerce.Api.Configuration;

internal static class SwaggerConfig
{
    private const string Version = "v1";
    private const string Title = "E-commerce API";

    public static void AddServices(IServiceCollection services)
    {
        services.AddSwaggerGen(options => options.SwaggerDoc(Version, new() { Title = Title, Version = Version }));
    }

    public static void Configure(WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        app.UseSwagger();
        app.UseSwaggerUI(options => options.SwaggerEndpoint($"./{Version}/swagger.json", $"{Title} {Version}"));
        app.MapGet("/", (HttpRequest request) => Results.Redirect($"{request.PathBase}/swagger"))
            .ExcludeFromDescription();
    }
}
