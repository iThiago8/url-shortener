# URL Shortener API

A REST API for creating short links, redirecting visitors and tracking clicks. Built with **C# and .NET 8** as a personal backend project focused on domain modeling, maintainability and separation of concerns.

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white) ![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4)

## Features

- Generate short codes using Base62 or supply a custom code.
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

- .NET 8 SDK (or a compatible newer SDK)
- Docker with Docker Compose, or an existing PostgreSQL instance

### 1. Clone the repository

```bash
git clone https://github.com/iThiago8/url-shortener.git
cd url-shortener
```

### 2. Start PostgreSQL

Create a local `.env` file at the repository root with a development-only password:

```dotenv
POSTGRES_PASSWORD=local-dev-only
```

```bash
docker compose up -d db
docker compose ps
```

Wait until the database is healthy. The Compose service uses port 5432, database `UrlShortener` and user `urlshortener`. If you already have PostgreSQL running, use its connection details instead.

### 3. Configure and run the API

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

To stop the local database, run `docker compose down`. The named volume retains data; adding `-v` deletes it.

## Project status

This is a portfolio project under development, not a production-ready public shortening service. Authentication and authorization are not complete, and the test projects are scaffolded but do not yet contain automated test cases.

Next steps include automated unit and integration tests, CI, authentication, stronger validation/error handling and protection against abuse. See the original [roadmap](ROADMAP.md) for additional planning notes.
