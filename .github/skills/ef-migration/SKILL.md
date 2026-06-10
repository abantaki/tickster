---
name: ef-migration
description: "EF Core migration workflow for Tickster. Use when adding, applying, reviewing, or rolling back database migrations. Covers model validation, migration creation, SQL review, and troubleshooting."
---

# EF Core Migration Workflow

## When to Use

- After adding or modifying domain entities in `Tickster.Core`
- After changing `ApplicationDbContext` fluent API configuration
- When you need to review generated migration SQL before applying
- When rolling back a migration

## Procedure

### 1. Verify Pending Model Changes

Ensure the solution builds cleanly before creating a migration:

```bash
dotnet build
```

### 2. Create the Migration

```bash
dotnet ef migrations add <MigrationName> --project src/Tickster.Web
```

**Naming conventions:** Use PascalCase descriptive names: `AddTicketsAndComments`, `AddPriorityIndex`, `ExtendApplicationUser`.

### 3. Review the Generated Migration

Open the new file in `src/Tickster.Web/Migrations/` and check:

- Correct columns, types, and nullability
- Foreign keys point to the right tables
- Indexes are created on frequently queried columns
- `Down()` method correctly reverses the `Up()` changes
- No unintended data-loss operations (column drops, type changes)

### 4. Preview the SQL (Optional)

```bash
dotnet ef migrations script --project src/Tickster.Web --idempotent
```

### 5. Apply the Migration

```bash
dotnet ef database update --project src/Tickster.Web
```

### 6. Verify

Connect to the local SQL Server (Docker) and confirm tables, columns, FKs, and indexes match expectations.

## Rollback

To undo the last migration (if not yet applied):

```bash
dotnet ef migrations remove --project src/Tickster.Web
```

To revert to a specific migration (if already applied):

```bash
dotnet ef database update <PreviousMigrationName> --project src/Tickster.Web
```

## Common Issues

| Problem | Solution |
|---------|----------|
| "Build failed" before migration | Fix compile errors first — EF needs a successful build |
| "No migrations configuration" | Ensure `ApplicationDbContext` is registered in `Program.cs` |
| "Pending model changes" warning | You have unapplied migrations — run `database update` first |
| Data loss warning | Review carefully; consider a two-step migration (add new column → migrate data → drop old) |
| Docker SQL Server not running | Run `docker compose up -d` first |
