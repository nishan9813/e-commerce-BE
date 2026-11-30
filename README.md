# E-commerce Backend

Minimal ASP.NET Core backend targeting .NET 10.

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and run the API from the repository root.

```sh
dotnet run --project src/ECommerce.Api
```

The `ECommerce.Api` launch profile starts the app in Development on port `5080`. Select that profile when running from an IDE. Open [Swagger UI](http://localhost:5080/swagger) to try the API endpoints or view the [OpenAPI JSON](http://localhost:5080/swagger/v1/swagger.json).

| Endpoint | Response |
| --- | --- |
| `GET /` | API name as JSON |
| `GET /ping` | `200 OK` with `pong` |
| `GET /health` | `200 OK` with `Healthy` when the API is running |

```sh
curl -i http://localhost:5080/ping
```
