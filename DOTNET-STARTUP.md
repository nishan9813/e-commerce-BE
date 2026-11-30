# How .NET starts the e-commerce API

This API starts in `Program.cs`. That file registers the services the app needs, defines its HTTP endpoints, and starts the web server.

## The pieces involved

- **C#** is the language used to write the application.
- **The .NET SDK** provides the `dotnet` command and the tools that build the application.
- **The .NET runtime** executes the compiled application.
- **ASP.NET Core** is the web framework. It provides the Kestrel web server, routing, and health checks used here.

The project file, [ECommerce.Api.csproj](src/ECommerce.Api/ECommerce.Api.csproj), selects the web SDK. [Directory.Build.props](Directory.Build.props) sets the shared target to .NET 10. When you run the API, the SDK builds the project into `ECommerce.Api.dll` and launches it.

## The starting point in Program.cs

[Program.cs](src/ECommerce.Api/Program.cs) uses C# top-level statements. The compiler creates the `Main` entry point, and execution begins at the first statement in the file.

1. `WebApplication.CreateBuilder(args)` prepares the app's configuration, logging, and services. The `args` value carries command-line options such as `--urls`.
2. `builder.Services.AddHealthChecks()` registers the built-in health-check service.
3. `builder.Build()` creates the web application using the registered services.
4. `app.MapGet("/", ...)` defines the route that returns the API name as JSON. `app.MapHealthChecks("/health")` exposes the health status over HTTP.
5. `app.Run()` starts Kestrel and keeps the application running until it shuts down.

## From request to response

When a client sends `GET /`, Kestrel receives the request. ASP.NET Core matches its method and path to the route in `Program.cs`, runs the handler, and sends back `200 OK` with `{"name":"E-commerce API"}`.

## Try it locally

From the repository root, start the API.

```sh
dotnet run --project src/ECommerce.Api
```

The `ECommerce.Api` launch profile sets the environment to Development and listens on `http://localhost:5080`.

From another terminal, call both endpoints.

```sh
curl -i http://localhost:5080/
curl -i http://localhost:5080/health
```

The health endpoint returns `200 OK` with `Healthy`. It reports the application's built-in health status. This project has no database or external dependency checks configured.
