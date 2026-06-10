# Tickster — Project Guidelines

## Tech Stack

- .NET 8, ASP.NET Core MVC, Razor Views
- EF Core + SQL Server (Docker locally, Azure SQL in production)
- ASP.NET Core Identity (roles: `User`, `Admin`)
- Bootstrap 5.3+ with CSS custom property overrides
- Docker Compose for local development
- xUnit for testing

## Project Structure

```
Tickster.sln
src/
  Tickster.Web/        # MVC app — controllers, views, Identity, wwwroot
  Tickster.Core/       # Domain models, enums, constants
```

- `Tickster.Web` references `Tickster.Core`
- Domain entities and enums live in `Tickster.Core`
- Controllers, ViewModels, views, and data access live in `Tickster.Web`

## C# Style

- File-scoped namespaces
- Nullable reference types enabled
- Expression-bodied members where concise (single-expression getters, simple methods)
- Primary constructors for DI in services and controllers
- `var` for obvious types; explicit types when the type isn't clear from context
- Async/await for all I/O operations (database, HTTP calls)

## EF Core Conventions

- Fluent API configuration in `ApplicationDbContext.OnModelCreating()` — no data annotations for relationships
- All entities have `Id` (int, auto-increment) and `CreatedAt` (DateTime, set on creation)
- Navigation properties on both sides of relationships
- Configure cascade delete rules explicitly
- Index frequently queried columns (Status, CreatorId)

## MVC & Auth Patterns

- `[Authorize]` on all controller actions; admin actions use `[Authorize(Roles = "Admin")]`
- ViewModels for all views — manual mapping (no AutoMapper), explicit for thesis clarity
- PRG (Post/Redirect/Get) for form submissions
- `TempData["Success"]` / `TempData["Error"]` for flash messages
- Return `Forbid()` for authorization failures, not `NotFound()`

## Design System

- All colors via CSS custom properties in `wwwroot/css/site.css`
- Semantic tokens: `--color-primary`, `--color-accent`, `--color-success`, `--color-warning`, `--color-danger`, `--color-info`
- Status tokens: `--status-open`, `--status-inprogress`, `--status-resolved`, `--status-closed`
- Priority tokens: `--priority-critical`, `--priority-high`, `--priority-medium`, `--priority-low`
- Bootstrap 5.3+ CSS variable overrides for theming — no hardcoded colors

## Build & Run Commands

```bash
docker compose up -d                          # Start local SQL Server
dotnet build                                  # Build solution
dotnet run --project src/Tickster.Web         # Run the web app
dotnet test                                   # Run all tests
dotnet ef migrations add <Name> --project src/Tickster.Web  # Create migration
dotnet ef database update --project src/Tickster.Web        # Apply migrations
```
