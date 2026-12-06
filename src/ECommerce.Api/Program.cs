using ECommerce.Api.Configuration;
using ECommerce.Api.Integrations.Postgres;

var builder = WebApplication.CreateBuilder(args);
EnvironmentConfig.Load(builder);
PostgresDatabase.Configure(builder);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "E-commerce API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("./v1/swagger.json", "E-commerce API v1"));
    app.MapGet("/", (HttpRequest request) => Results.Redirect($"{request.PathBase}/swagger"))
        .ExcludeFromDescription();
}

app.MapControllers();
app.MapHealthChecks("/health/ready");

app.Run();
