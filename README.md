# aspnet-api

A minimal ASP.NET Core API organized into vertical slices.

## Features

This project includes:

- ASP.NET Core minimal API with OpenAPI and Swagger UI
- API key authentication and BCrypt password hashing
- PostgreSQL access with SqlKata and Npgsql
- SQL migrations managed by DbUp
- Reverse proxy support with forwarded headers
- Request validation with FluentValidation
- Structured logging with NLog
- Unit and integration tests with xUnit and Testcontainers

## Requirements

* [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
* PostgreSQL
* Docker to run integration tests

## Installation

Clone the repository and enter the project directory:

```
git clone https://github.com/odan/aspnet-api.git --depth 1 {my-app-name}
cd {my-app-name}
```

Replace `{my-app-name}` with the directory name you want to use.

Create a new PostgreSQL database.

```sql
CREATE DATABASE my_api;
```

Modify the database name accordingly.

Create `src/.env` with the development connection string and API key:

```env
ConnectionStrings__Default=Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=my_api

API_KEY=secret
```

Modify the database and credentials accordingly.

## Usage

Run the API in development mode:

```sh
dotnet run --project src/Demo.csproj
```

The default HTTP profile serves the API at `http://localhost:5198`. The root endpoint and OpenAPI document are public.
Routes under `/api` require the configured `X-API-Key` header.

```sh
curl -H "X-API-Key: secret" http://localhost:5198/api/users
```

## Structure

The runtime API is the `Demo` project. Use cases are organized as vertical slices under `Application`; technical adapters live under `Infrastructure`. `Program.cs` is the composition root for configuration, dependency injection, middleware, and routes.

```
src/
├── Demo.csproj
├── Program.cs                                 # Composition root
├── Application/                               # Use cases (vertical slices)
│   ├── Home/
│   │   └── HomeHandler.cs
│   └── Users/                                 # User use case slices
├── Infrastructure/                            # Technical adapters
│   ├── Exceptions/
│   │   └── ErrorExceptionHandler.cs           # 500 Problem Details
│   ├── Table/
│   │   ├── Table.cs                           # Typed SqlKata table names/aliases
│   │   └── UsersTable.cs                      # User table and column definitions
│   ├── Persistence/
│   │   ├── DatabaseMigrator.cs                # DbUp / Migrations on startup
│   │   ├── ITransactionFactory.cs
│   │   └── NpgsqlTransactionFactory.cs
│   ├── Migrations/
│   │   └── 00000000000000_Init.sql            # Initial database schema
│   ├── Schema/
│   │   └── schema.sql                         # Canonical current schema
│   ├── Security/
│   │   ├── ApiKeyAuthenticationHandler.cs     # X-API-Key
│   │   └── PasswordHasher.cs
│   └── Services/
│       └── ServiceExtensions.cs               # DI container definitions
├── Usings.cs
├── appsettings.json                           # Base configuration
├── appsettings.Development.json
├── appsettings.Test.json
└── appsettings.Production.json

tests/
├── Demo.Tests.csproj
├── ApplicationFactory.cs                      # Test host and PostgreSQL container
├── TestDatabaseExtensions.cs                  # Table resets
├── Endpoints/                                 # HTTP integration tests
└── Infrastructure/                            # Transaction tests
```

## OpenAPI and Swagger UI

The generated OpenAPI document is JSON at `/openapi/v1.json`. Swagger UI is available at `/swagger` and reads that document. Operations that require the `ApiKey` policy document the `X-API-Key` header.

## Migrations

Migrations are plain SQL files in `src/Infrastructure/Migrations` and are executed with DbUp on startup. `src/Infrastructure/Schema/schema.sql` is the canonical current schema.

### Add migration

Add a new SQL file to `src/Infrastructure/Migrations` with a UTC datetime prefix in `yyyyMMddHHmmss` format, followed by an underscore and descriptive name. For example:

```
20261201143000_AddExampleColumn.sql
```

Then run the application. DbUp applies pending scripts automatically.

## Reverse proxy headers

When running behind HAProxy, forward the client address, original scheme, and public host to the application:

```haproxy
option forwardfor
http-request set-header X-Forwarded-Proto https if { ssl_fc }
http-request set-header X-Forwarded-Host %[req.hdr(Host)]
```

ASP.NET Core processes `X-Forwarded-For`, `X-Forwarded-Proto`, and `X-Forwarded-Host` before the rest of the middleware pipeline. It trusts loopback proxies by default, so HAProxy must connect from a loopback address. Forwarded headers from other proxy addresses are ignored unless the application is configured to trust them.

## Development

`Program.cs` maps routes to static handler methods. Handlers validate requests and coordinate repositories; repositories access PostgreSQL through the scoped SqlKata `QueryFactory`. FluentValidation failures map to `400` Problem Details, and unexpected exceptions map to `500` Problem Details.

Infrastructure and application services are registered through `AddInfrastructure` and `AddApplication`. Database migrations run automatically at startup. See [Database transactions](docs/database-transactions.md) for transaction boundaries and repository usage.

### Commands

To build and run the application in debug mode, run:

```
dotnet run --project src/Demo.csproj
```

Running a release build:

```
dotnet run --project src/Demo.csproj --configuration Release
```

Build a project and its dependencies:

```
dotnet build
```

Building a project and its dependencies using Release configuration:

```
dotnet build --configuration Release
```

Cleaning the bin and obj directories:

```bash
./clean.sh
```

Publish:

```bash
./publish.sh
```

The script runs the `PublishLinux` target in `src/Demo.csproj`.

The target publishes only `Demo`, excludes Development and Test settings,
and creates `artifacts/demo-linux-x64.zip`.

### Code style

Install the `dotnet-format` package:

```
dotnet tool install --global dotnet-format
```

Checking code styles:

```
dotnet format --verify-no-changes
```

Fixing code styles:

```
dotnet format -v d
```

## Change log

See [CHANGELOG.md](CHANGELOG.md) for recent changes.

## Testing

Tests use xUnit and **Testcontainers** to start a PostgreSQL test database. Docker must be running before you run the tests.

Run the test suite with:

```
dotnet test
```

For running and viewing test coverage in Visual Studio Code, install these recommended extensions:

- [.NET Core Test Explorer](https://marketplace.visualstudio.com/items?itemName=formulahendry.dotnet-test-explorer) discovers and runs the xUnit tests from the Testing view.
- [Coverage Gutters](https://marketplace.visualstudio.com/items?itemName=ryanluker.vscode-coverage-gutters) displays coverage from the LCOV report produced by the configured test arguments.

## Documentation

See [docs/](docs/)

