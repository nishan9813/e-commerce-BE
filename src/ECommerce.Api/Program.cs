var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "E-commerce API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("./v1/swagger.json", "E-commerce API v1"));
}

app.MapGet("/", () => TypedResults.Ok(new { name = "E-commerce API" }));
app.MapGet("/ping", () => Results.Text("pong"))
    .Produces<string>(contentType: "text/plain");
app.MapHealthChecks("/health");

app.Run();
