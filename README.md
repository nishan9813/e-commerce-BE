# E-commerce Backend

Minimal ASP.NET Core backend targeting .NET 10.

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and run the API from the repository root.

```sh
dotnet run --project src/ECommerce.Api --urls http://localhost:5080
```

| Endpoint | Response |
| --- | --- |
| `GET /` | API name as JSON |
| `GET /ping` | `200 OK` with `pong` |
| `GET /health` | `200 OK` with `Healthy` when the API is running |

```sh
curl -i http://localhost:5080/ping
```
