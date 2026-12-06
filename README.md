# E-commerce Backend

An ASP.NET Core project targeting .NET 10. User features will go in `src/ECommerce.Api/Features/Users/`. The folder is ready for the first user endpoint.

## Local development

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), then copy the configuration template and run the API from the repository root.

```sh
test -e .env || cp .env.example .env
dotnet run --project src/ECommerce.Api
```

The `ECommerce.Api` launch profile starts the app in Development at `http://localhost:5080` by default. Open that address to reach [Swagger UI](http://localhost:5080/swagger). If you change `URLS` in `.env`, restart the API and use the address shown in the `Now listening on` startup message.

Use one `KEY=value` entry per line and start comments with `#`. Keys are case-insensitive and must be unique. `.env` is optional. If the file is unreadable or malformed, startup reports its path without printing setting values. Git ignores `.env`. Put shared defaults in `.env.example` and keep secrets out of the template.

Set `DB_URL` in `.env` to connect to PostgreSQL.

```dotenv
DB_URL=postgresql://user:password@db.example.com:5432/ecommerce?sslmode=verify-full
```

Percent-encode reserved characters in credentials, for example `%40` for `@` and `%23` for `#`. The API accepts `postgresql://` and `postgres://`, defaults to port `5432`, and supports the URL options `sslmode`, `sslrootcert`, `channel_binding`, `connect_timeout`, and `application_name`.

## Run with Docker Compose

Copy `.env.example` to `.env` if needed and set `DB_URL` to your database URL. Use a hostname that the API container can reach.

```sh
docker compose up -d --build --wait
```

Compose injects `.env` into the containers at runtime. `API_PORT` defaults to `8080` and controls the API’s host port. Open [the readiness endpoint](http://localhost:8080/health/ready) to check the connection. It runs `SELECT 1` and returns HTTP `200` when the query succeeds or `503` when the database is unavailable or unconfigured.

To provision a local PostgreSQL container, set `POSTGRES_PASSWORD` in `.env` and optionally set `POSTGRES_USER` and `POSTGRES_DB`, which default to `postgres` and `ecommerce`. Use your existing database name and credentials if you already have a PostgreSQL volume. Start the database with `docker compose up -d --wait postgres`, then set `DB_URL` using host `postgres` for the Compose API or `127.0.0.1` for `dotnet run` on your host. The `POSTGRES_*` settings initialize the local PostgreSQL container.

## Deployment configuration

The API reads the repository `.env` only in Development. Standard ASP.NET Core configuration sources take precedence over values from `.env`. In deployed environments, set configuration through the hosting platform and inject secrets from its secret store. Use `__` for nested environment variable keys, such as `Logging__LogLevel__Default`.

Set `DB_URL` through the hosting platform. Use `sslmode=verify-full` and configure a trusted certificate authority for the database. [Npgsql TLS configuration](https://www.npgsql.org/doc/security.html)
