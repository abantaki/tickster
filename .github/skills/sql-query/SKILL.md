---
name: sql-query
description: "Run SQL queries against the local Dockerized SQL Server for Tickster. Use when inspecting data, debugging seed issues, verifying migrations, or troubleshooting Identity/auth problems."
---

# Running SQL Queries Against Local Database

## When to Use

- Debugging login or Identity issues (checking users, roles, claims)
- Verifying seed data was created correctly
- Inspecting table contents after a migration
- Ad-hoc data queries during development

## Prerequisites

- Docker container `tickster-sqlserver` running (`docker compose ps`)
- Database `TicksterDb` exists (migrations applied)

## How to Run Queries

The `sqlcmd` binary inside the SQL Server 2022 container is at:

```
/opt/mssql-tools18/bin/sqlcmd
```

**Do NOT use** `/opt/mssql-tools/bin/sqlcmd` or `/opt/mssql-tools2/bin/sqlcmd` — they don't exist in this image.

### Basic command pattern

```bash
docker exec tickster-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong!Passw0rd' \
  -d TicksterDb -C \
  -Q "SELECT * FROM MyTable" -W
```

### Important flags

| Flag | Purpose |
|------|---------|
| `-S localhost` | Server (inside the container, localhost is the SQL instance) |
| `-U sa` | Login as the `sa` user |
| `-P '...'` | SA password — **use single quotes** to avoid zsh `!` expansion |
| `-d TicksterDb` | Target database |
| `-C` | Trust the server certificate (required for mssql-tools18) |
| `-Q "..."` | Run query and exit |
| `-W` | Strip trailing whitespace from output columns |

### Shell quoting

The SA password contains `!` which triggers zsh history expansion. **Always wrap `-P` value in single quotes**, not double quotes:

```bash
# CORRECT
-P 'YourStrong!Passw0rd'

# WRONG — zsh will expand `!Passw0rd`
-P "YourStrong!Passw0rd"
```

## Common Queries

### List all users
```bash
docker exec tickster-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong!Passw0rd' -d TicksterDb -C -W \
  -Q "SELECT Id, UserName, Email, EmailConfirmed FROM AspNetUsers"
```

### Check user roles
```bash
docker exec tickster-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong!Passw0rd' -d TicksterDb -C -W \
  -Q "SELECT u.Email, r.Name AS Role FROM AspNetUserRoles ur JOIN AspNetRoles r ON ur.RoleId = r.Id JOIN AspNetUsers u ON ur.UserId = u.Id"
```

### List all roles
```bash
docker exec tickster-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong!Passw0rd' -d TicksterDb -C -W \
  -Q "SELECT Id, Name FROM AspNetRoles"
```

### List all tables
```bash
docker exec tickster-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong!Passw0rd' -d TicksterDb -C -W \
  -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME"
```

### Describe a table's columns
```bash
docker exec tickster-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong!Passw0rd' -d TicksterDb -C -W \
  -Q "SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='AspNetUsers' ORDER BY ORDINAL_POSITION"
```

## Troubleshooting

| Problem | Solution |
|---------|----------|
| `zsh: event not found` | You used double quotes around the password — switch to single quotes |
| `stat /opt/mssql-tools2/bin/sqlcmd: no such file` | Wrong path — use `/opt/mssql-tools18/bin/sqlcmd` |
| `Login failed for user 'sa'` | Check password matches `.env` / `appsettings.Development.json` |
| `Cannot open database "TicksterDb"` | Migrations haven't been applied — run `dotnet ef database update --project src/Tickster.Web` |
