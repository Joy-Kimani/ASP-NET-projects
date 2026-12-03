# ContosoPizza (withEFCore)

A learning project built while following an **Entity Framework Core for Beginners** course — completed using **VS Code on Linux** instead of Visual Studio, with SQL Server running in Docker since native MSSQL wasn't available locally.

## About

This is an ASP.NET Core web application used to practice EF Core fundamentals: setting up a `DbContext`, running migrations against a real database, scaffolding CRUD pages, and layering in authentication. It's a hands-on companion to the course material, adapted for a Linux dev environment.

## Tech Stack

- **ASP.NET Core** (minimal APIs + Razor Pages)
- **Entity Framework Core** — migrations, DbContext, LINQ queries
- **SQL Server** — running in a Docker container
- **JWT Authentication** — register/login endpoints with token-based auth
- **VS Code** — as the primary IDE (in place of Visual Studio)

## Project Structure

```
withEFCore/
├── Data/
│   ├── db.sql
│   └── withEFCoreContext.cs      # EF Core DbContext
├── Migrations/                   # EF Core migration history
├── Models/
│   ├── Customer.cs
│   ├── Order.cs
│   ├── OrderDetail.cs
│   ├── Product.cs
│   └── User.cs
├── Pages/                        # Scaffolded Razor Pages (Product CRUD)
├── Services/
└── Program.cs                    # App configuration, endpoints, seeding
```

## Features Implemented

- [x] EF Core `DbContext` wired up and migrated against a Dockerized SQL Server instance
- [x] Scaffolded Razor Pages providing full CRUD on `Product` data
- [x] Database seeding on startup (adds sample products if none exist)
- [x] JWT authentication — `/register` and `/login` endpoints, token generation, protected `/api/products` routes
- [ ] Input validation
- [ ] Logging and structured error handling

## Getting Started

### Prerequisites

- .NET SDK
- Docker (for running SQL Server locally)

### Running SQL Server via Docker

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD= "passoword"" \
  -p 1433:1433 --name sql-server -d mcr.microsoft.com/mssql/server
```

### Apply Migrations

```bash
dotnet ef database update
```

### Run the App

```bash
dotnet run
```

The app will seed the database with sample products (if empty) and expose:

- `GET /` — health check ("Hello World!")
- `POST /register` — create a new user
- `POST /login` — authenticate and receive a JWT
- `GET/POST/etc. /api/products` — protected product endpoints
- Razor Pages UI for managing products

## Notes

This project follows a Visual Studio–based course, so some steps (e.g. SQL Server setup, GUI-driven scaffolding) were adapted for a VS Code + Linux + Docker workflow. Progress has been shared periodically on LinkedIn.

## What's Next

- Add validation for incoming request models
- Introduce logging (e.g. `ILogger`) and centralized error handling
- Expand test coverage
