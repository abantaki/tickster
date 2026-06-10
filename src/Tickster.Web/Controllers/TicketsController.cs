using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickster.Core.Enums;
using Tickster.Core.Models;
using Tickster.Web.Data;
using Tickster.Web.Models;
using Tickster.Web.ViewModels;

namespace Tickster.Web.Controllers;

[Authorize]
public class TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(TicketStatus? status, TicketPriority? priority)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var query = context.Tickets
            .Where(t => t.CreatorId == userId)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TicketSummaryViewModel
            {
                Id = t.Id,
                Title = t.Title,
                Category = t.Category,
                Priority = t.Priority,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();

        var model = new TicketListViewModel
        {
            Tickets = tickets,
            FilterStatus = status,
            FilterPriority = priority
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");

        var ticket = await context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null)
            return NotFound();

        if (ticket.CreatorId != userId && !isAdmin)
            return Forbid();

        var creatorUser = await userManager.FindByIdAsync(ticket.CreatorId);
        var assignedAdmin = ticket.AssignedAdminId is not null
            ? await userManager.FindByIdAsync(ticket.AssignedAdminId)
            : null;

        // Load comment authors
        var authorIds = ticket.Comments.Select(c => c.AuthorId).Distinct().ToList();
        var authors = await context.Users
            .Where(u => authorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u);

        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        var adminUserIds = adminRole is not null
            ? await context.UserRoles.Where(ur => ur.RoleId == adminRole.Id).Select(ur => ur.UserId).ToListAsync()
            : [];

        var model = new TicketDetailsViewModel
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category,
            Priority = ticket.Priority,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            CreatorName = GetDisplayName(creatorUser),
            AssignedAdminName = assignedAdmin is not null ? GetDisplayName(assignedAdmin) : null,
            IsCreator = ticket.CreatorId == userId,
            CanEdit = ticket.CreatorId == userId && ticket.Status == TicketStatus.Open,
            Comments = ticket.Comments
                .OrderBy(c => c.CreatedAt)
                .Select(c =>
                {
                    authors.TryGetValue(c.AuthorId, out var author);
                    return new CommentViewModel
                    {
                        Id = c.Id,
                        Content = c.Content,
                        CreatedAt = c.CreatedAt,
                        AuthorName = GetDisplayName(author),
                        IsAdmin = adminUserIds.Contains(c.AuthorId)
                    };
                })
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TicketCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var ticket = new Ticket
        {
            Title = model.Title,
            Description = model.Description,
            Category = model.Category,
            Priority = model.Priority,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow,
            CreatorId = userId
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        TempData["Success"] = "Ticket created successfully.";
        return RedirectToAction(nameof(Details), new { id = ticket.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var ticket = await context.Tickets.FindAsync(id);

        if (ticket is null)
            return NotFound();

        if (ticket.CreatorId != userId)
            return Forbid();

        if (ticket.Status != TicketStatus.Open)
        {
            TempData["Error"] = "Only tickets with Open status can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var model = new TicketEditViewModel
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category,
            Priority = ticket.Priority,
            Status = ticket.Status
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TicketEditViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var ticket = await context.Tickets.FindAsync(id);

        if (ticket is null)
            return NotFound();

        if (ticket.CreatorId != userId)
            return Forbid();

        if (ticket.Status != TicketStatus.Open)
        {
            TempData["Error"] = "Only tickets with Open status can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        ticket.Title = model.Title;
        ticket.Description = model.Description;
        ticket.Category = model.Category;
        ticket.Priority = model.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Ticket updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private static string GetDisplayName(ApplicationUser? user)
    {
        if (user is null)
            return "Unknown";

        var fullName = $"{user.FirstName} {user.LastName}".Trim();
        return string.IsNullOrEmpty(fullName) ? user.Email ?? "Unknown" : fullName;
    }
}
