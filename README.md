# URL Shortener API

A REST API for creating short links, redirecting visitors and tracking clicks. Built with **C# and .NET 8** as a personal backend project focused on domain modeling, maintainability and separation of concerns.

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white) ![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4)

## Features

- Generate short codes using Base62 or supply a custom code (up to seven ASCII letters, digits, hyphens or underscores).
- Redirect short links to the original URL.
- List links and retrieve their metadata.
- Record clicks and query aggregate analytics by time period.
- Deactivate links without deleting their records.
- Persist links and click events in PostgreSQL.

## Architecture

The solution follows Clean Architecture principles, with Domain-Driven Design (DDD) and CQRS to separate domain logic, application use cases and infrastructure.

```text
HTTP request
    ↓
API controllers
    ↓
Application (MediatR handlers + validation)
    ↓
Domain (entities, value objects, repository contracts)
    ↕
Infrastructure (EF Core repositories + PostgreSQL)
```

| Layer | Responsibility |
| --- | --- |
| API | HTTP endpoints, dependency injection and Swagger |
| Application | Commands, queries, handlers, DTOs and FluentValidation |
| Domain | Entities, value objects and business rules |
| Infrastructure | EF Core, PostgreSQL, migrations and code generation |
| Presentation | Placeholder project for future presentation concerns |

**Stack:** .NET 8, ASP.NET Core, MediatR, FluentValidation, EF Core, Npgsql, PostgreSQL, Serilog and Swagger/OpenAPI.

## Getting started

### Prerequisites

- Docker with Docker Compose for the complete stack
- .NET 8 SDK (or a compatible newer SDK) only when running or testing the API outside Docker

### 1. Clone the repository

```bash
git clone https://github.com/iThiago8/url-shortener.git
cd url-shortener
```

### 2. Start the complete stack

Create a local `.env` file at the repository root with a development-only password:

```dotenv
POSTGRES_PASSWORD=local-dev-only
```

```bash
docker compose up --build -d
docker compose ps
```

Compose starts PostgreSQL and the API, waits for the database health check, and applies migrations when the API starts. Open [Swagger UI](http://localhost:5162/swagger/index.html) when the API is ready. Both published ports bind to localhost. This setup is intended for local development only.

### Alternative: Run the API with the .NET SDK

Start just PostgreSQL with `docker compose up -d db` (stop the containerized API with `docker compose stop api` if it is running). The database listens on port 5432. You can also use an existing PostgreSQL instance.

Set the connection string using an environment variable instead of committing credentials. Use the same password as in your local database configuration.

Bash:

```bash
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=UrlShortener;Username=urlshortener;Password=local-dev-only'
dotnet run --project UrlShortener/src/UrlShortener.API/UrlShortener.API.csproj --launch-profile http
```

PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5432;Database=UrlShortener;Username=urlshortener;Password=local-dev-only'
dotnet run --project UrlShortener/src/UrlShortener.API/UrlShortener.API.csproj --launch-profile http
```

With the development launch profile, the application applies database migrations at startup. Open [Swagger UI](http://localhost:5162/swagger/index.html) to explore the endpoints.

## API reference

| Method | Path | Description |
| --- | --- | --- |
| POST | `/api/urls` | Create a short URL |
| GET | `/api/urls` | List URLs |
| GET | `/api/urls/{code}` | Retrieve URL metadata |
| GET | `/{code}` | Redirect to the original URL |
| GET | `/api/analytics/{code}?period=Last7Days` | Get click analytics |
| DELETE | `/api/urls/{id}` | Deactivate a URL |

Create a link (choose an unused custom code, or omit it for automatic generation):

```bash
curl -X POST http://localhost:5162/api/urls \
  -H 'Content-Type: application/json' \
  -d '{"originalUrl":"https://example.com","customCode":"demo123"}'
```

Follow the link and check its analytics:

```bash
curl -i http://localhost:5162/demo123
curl 'http://localhost:5162/api/analytics/demo123?period=Last7Days'
```

Analytics supports `AllTime`, `Last24Hours`, `Last7Days` and `Last30Days`. Click recording is asynchronous, so new clicks may not appear immediately. Additional requests are available in the [HTTP request file](UrlShortener/src/UrlShortener.API/UrlShortener.API.http).

To stop the local stack, run `docker compose down`. The named volume retains data; adding `-v` deletes it.

## Testing and CI

Run the unit tests with the .NET SDK:

```bash
dotnet test UrlShortener/tests/UrlShortener.UnitTests/UrlShortener.UnitTests.csproj -c Release
```

The [GitHub Actions workflow](.github/workflows/ci.yml) builds the API, runs xUnit tests, builds the Docker image, starts PostgreSQL and exercises the actual HTTP endpoints (creation, listing, redirect, analytics, validation and deactivation) against the database.

## Project status

This is a portfolio project under development, not a production-ready public shortening service. Authentication and authorization are not complete. Unit tests cover URL and code validation, entity lifecycle and command-handler behavior; CI includes container-based API smoke tests. Dedicated integration and architecture test projects remain scaffolded.

Next steps include broader integration and architecture tests, authentication, concurrency handling, rate limiting and protection against abuse. See the original [roadmap](ROADMAP.md) for additional planning notes.
