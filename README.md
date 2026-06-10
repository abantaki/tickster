# Tickster

A web-based ticketing system built with ASP.NET Core MVC, EF Core, and SQL Server. Users create and track support tickets; admins manage and resolve them.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## Getting Started

### 1. Set up environment variables

Copy the example file and adjust if needed:

```bash
cp .env.example .env
```

### 2. Start SQL Server

```bash
docker compose up -d
```

### 3. Apply database migrations

```bash
dotnet ef database update --project src/Tickster.Web
```

### 4. Run the application

```bash
dotnet run --project src/Tickster.Web
```

The app will be available at `https://localhost:5001` (or the port shown in console output).

### Default Admin Account

On first run, the app seeds an admin user from `appsettings.Development.json`:

- **Email:** `admin@tickster.local`
- **Password:** `123`

## Project Structure

```
Tickster.sln
src/
  Tickster.Web/        # MVC app — controllers, views, Identity, wwwroot
  Tickster.Core/       # Domain models, enums, constants
```

## Useful Commands

| Command | Description |
|---------|-------------|
| `docker compose up -d` | Start local SQL Server |
| `docker compose down` | Stop local SQL Server |
| `dotnet build` | Build the solution |
| `dotnet run --project src/Tickster.Web` | Run the web app |
| `dotnet test` | Run all tests |
| `dotnet ef migrations add <Name> --project src/Tickster.Web` | Create a new migration |
| `dotnet ef database update --project src/Tickster.Web` | Apply migrations |

## Client-Side Libraries

Third-party libraries (Bootstrap, jQuery) are managed via [LibMan](https://learn.microsoft.com/en-us/aspnet/core/client-side/libman/). To restore them:

```bash
dotnet tool install -g Microsoft.Web.LibraryManager.Cli   # one-time
libman restore --project src/Tickster.Web
```
