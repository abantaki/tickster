---
name: docker-dev
description: "Local Docker development environment for Tickster. Use when setting up, starting, stopping, or troubleshooting the local SQL Server Docker container and development workflow."
---

# Docker Local Development

## When to Use

- Setting up the project for the first time
- Starting or restarting the local SQL Server
- Troubleshooting database connection issues
- Resetting the local database

## Prerequisites

- Docker Desktop installed and running
- `.env` file at repo root (copy from `.env.example`)

## Procedure

### 1. Create Environment File

```bash
cp .env.example .env
# Edit .env and set a strong SA_PASSWORD
```

### 2. Start SQL Server

```bash
docker compose up -d
```

### 3. Verify the Container Is Running

```bash
docker compose ps
```

Expect the `sqlserver` service with status `running` and port `1433` mapped.

### 4. Apply Migrations

```bash
dotnet ef database update --project src/Tickster.Web
```

### 5. Run the App

```bash
dotnet run --project src/Tickster.Web
```

## Common Commands

| Command | Purpose |
|---------|---------|
| `docker compose up -d` | Start SQL Server in background |
| `docker compose down` | Stop SQL Server (data persists in volume) |
| `docker compose down -v` | Stop and **delete all data** (fresh start) |
| `docker compose logs sqlserver` | View SQL Server logs |
| `docker compose ps` | Check container status |

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Container exits immediately | Check `docker compose logs sqlserver` — usually a weak SA_PASSWORD (needs uppercase, lowercase, digit, symbol, 8+ chars) |
| "Connection refused" on port 1433 | Container may still be starting — wait 10-15 seconds after `up -d`; check `docker compose ps` |
| "Login failed for user 'sa'" | Verify `SA_PASSWORD` in `.env` matches the connection string in `appsettings.Development.json` |
| Port 1433 already in use | Another SQL Server instance is running — stop it or change the port mapping in `docker-compose.yml` |
| Want a fresh database | Run `docker compose down -v` then `docker compose up -d` and re-apply migrations |
