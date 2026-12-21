# IronNet Web API template (TestAPI)

A ready-to-run ASP.NET Core Web API built on [IronNet](https://github.com/murataltinisik/IronNet):
users, roles and permissions, JWT sign-in with refresh tokens, sessions, API keys, audit logs,
backups and system tools. 18 controllers, 75 endpoints, every one with its validation, business
rules, permissions and translations (Turkish and English).

It is the starting point for new IronNet projects: IronNet Studio's new project wizard and the
IronNet Claude Skill (`/ironnet:new-project`) both create a solution from it, with `TestAPI`
renamed to your project's name. The matching React admin panel is
[IronNet.Client](https://github.com/murataltinisik/IronNet.Client).

Documentation: [murataltinisik.github.io/IronNet.Documentation](https://murataltinisik.github.io/IronNet.Documentation/)

## Requirements

- .NET 10 SDK
- SQL Server (2019 or later, or the `mcr.microsoft.com/mssql/server` container)
- Redis (cache and rate limiting)
- The `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

IronNet comes from nuget.org (`IronNet.*` 1.0.0); no IronNet source folder is needed.

## Start

```bash
git clone https://github.com/murataltinisik/IronNet.TestAPI.git
cd IronNet.TestAPI

# Settings: every key is explained in the file.
cp TestAPI/.env.example TestAPI/.env
# Fill in the connection strings, the secrets (openssl rand -base64 32) and Seed__Admin__Password.

# Database
dotnet ef migrations add InitialCreate --project TestAPI.Infrastructure --startup-project TestAPI
dotnet ef database update --project TestAPI.Infrastructure --startup-project TestAPI

# Run from the API folder: .env is read from the working directory.
cd TestAPI
dotnet run -- --seed   # creates the first administrator from Seed__Admin__* and exits
dotnet run             # http://localhost:5010
```

In Development the API reference (Scalar) is at `http://localhost:5010/scalar`. Sign in with
`POST /api/v1/Auth/login` using the administrator from `.env`, then send the access token as
`Authorization: Bearer <token>`.

## Layout

| Project | |
|---|---|
| `TestAPI` | Web host: `Program.cs`, thin controllers (`api/v{version}/[controller]`), middleware, `lang/*.json` |
| `TestAPI.Business` | Features: commands and queries (MediatR), validators, business rules, mapping profiles |
| `TestAPI.Entity` | Entities and enums |
| `TestAPI.Infrastructure` | `ApplicationDbContext`, entity configurations, repositories, seed data |

The layers reference each other only this way: API → Business, Infrastructure; Business → Entity;
Infrastructure → Business, Entity.

## Features

| Area | Controllers |
|---|---|
| Sign-in | `Auth` (login, register, two-factor, refresh token, logout, password reset), `VerificationCodes` |
| Users | `Users` (including personal data export and erase), `UserSettings`, `UserMetaDatas`, `MetaDataKeys` |
| Access | `Roles`, `Permissions`, `UserRoles`, `UserPermissions`, `ApiKeys` |
| Sessions | `UserSessions`, `LoginHistories` |
| Operations | `AuditLogs`, `Logs`, `Backups`, `BlackListIps`, `SystemControl` |

Lists are paged and can be filtered and sorted on the fields each feature allows.

## CI

`.github/workflows/ci.yml` builds the solution and runs the IronNet checker, which catches
mistakes that compile but fail at run time (permissions missing from the seed, missing language
keys, `SaveChanges` in handlers…).

## License

[MIT](LICENSE)
