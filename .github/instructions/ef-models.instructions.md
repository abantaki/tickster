---
description: "Use when creating or editing EF Core entities, enums, or DbContext configuration. Covers fluent API, relationships, and indexing conventions."
applyTo: "**/Tickster.Core/**/*.cs, **/Data/**/*.cs"
---

# EF Core & Domain Model Conventions

- Fluent API configuration in `ApplicationDbContext.OnModelCreating()` — no data annotations for relationships
- All entities have `Id` (int, auto-increment) and `CreatedAt` (`DateTime`, set on creation)
- Navigation properties on both sides of every relationship
- Configure cascade delete rules explicitly — don't rely on EF defaults
- Index frequently queried columns: `Status`, `CreatorId`, `AssignedAdminId`
- Use `string?` for nullable FK navigation and `required` for non-nullable references where appropriate

```csharp
// Example fluent config
modelBuilder.Entity<Ticket>(entity =>
{
    entity.HasOne(t => t.Creator)
          .WithMany(u => u.CreatedTickets)
          .HasForeignKey(t => t.CreatorId)
          .OnDelete(DeleteBehavior.Restrict);

    entity.HasIndex(t => t.Status);
    entity.HasIndex(t => t.CreatorId);
});
```
