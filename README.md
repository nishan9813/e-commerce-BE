# E-commerce Backend

An ASP.NET Core project targeting .NET 10. User features will go in `src/ECommerce.Api/Features/Users/`. The folder is ready for the first user endpoint.

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and run the API from the repository root.

```sh
dotnet run --project src/ECommerce.Api
```

The `ECommerce.Api` launch profile starts the app in Development on port `5080`. [Swagger UI](http://localhost:5080/swagger) will list the user endpoints as they are added.
