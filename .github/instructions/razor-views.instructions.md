---
description: "Use when creating or editing Razor views (.cshtml). Covers design system tokens, Tag Helpers, validation, flash messages, and layout partials."
applyTo: "**/*.cshtml"
---

# Razor View Conventions

- Use Tag Helpers (`asp-for`, `asp-action`, `asp-controller`) over HTML helpers
- Use CSS custom properties from `wwwroot/css/site.css` — never hardcode colors
- Status badges use `--status-open`, `--status-inprogress`, `--status-resolved`, `--status-closed`
- Priority pills use `--priority-critical`, `--priority-high`, `--priority-medium`, `--priority-low`
- Flash messages: render `_FlashMessages.cshtml` partial; set via `TempData["Success"]` / `TempData["Error"]`
- Breadcrumbs: use `_Breadcrumbs.cshtml` partial
- jQuery Unobtrusive Validation is wired into `_Layout.cshtml` — server-side validation is the primary defense
- All views use strongly-typed ViewModels (`@model SomeViewModel`), not `ViewBag`/`ViewData`
- Forms use `asp-validation-summary="ModelOnly"` and `asp-validation-for` per field
