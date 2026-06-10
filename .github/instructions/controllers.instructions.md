---
description: "Use when creating or editing ASP.NET Core MVC controllers. Covers authorization, ViewModels, PRG pattern, and flash messages."
applyTo: "**/Controllers/**/*.cs"
---

# Controller Conventions

- `[Authorize]` on every action; admin actions add `[Authorize(Roles = "Admin")]`
- Use ViewModels for all views — manual mapping, no AutoMapper
- Follow PRG (Post/Redirect/Get) for form submissions: POST validates → saves → `RedirectToAction`
- Flash messages on redirect: `TempData["Success"] = "..."` or `TempData["Error"] = "..."`
- Return `Forbid()` for authorization failures, not `NotFound()`
- Async/await for all database and I/O calls
- Primary constructors for dependency injection
- Validate `ModelState.IsValid` before processing any POST action

```csharp
// Example pattern
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(TicketCreateViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    // Map, save, redirect
    TempData["Success"] = "Ticket created.";
    return RedirectToAction(nameof(Index));
}
```
