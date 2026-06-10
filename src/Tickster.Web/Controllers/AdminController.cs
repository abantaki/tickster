using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickster.Core.Enums;
using Tickster.Core.Models;
using Tickster.Web.Data;
using Tickster.Web.Models;
using Tickster.Web.Services;
using Tickster.Web.ViewModels;

namespace Tickster.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    TicketWorkflowService workflowService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var tickets = await context.Tickets.ToListAsync();

        var model = new AdminDashboardViewModel
        {
            TotalTickets = tickets.Count,
            OpenTickets = tickets.Count(t => t.Status == TicketStatus.Open),
            InProgressTickets = tickets.Count(t => t.Status == TicketStatus.InProgress),
            ResolvedTickets = tickets.Count(t => t.Status == TicketStatus.Resolved),
            ClosedTickets = tickets.Count(t => t.Status == TicketStatus.Closed),
            CriticalTickets = tickets.Count(t => t.Priority == TicketPriority.Critical),
            HighTickets = tickets.Count(t => t.Priority == TicketPriority.High),
            MediumTickets = tickets.Count(t => t.Priority == TicketPriority.Medium),
            LowTickets = tickets.Count(t => t.Priority == TicketPriority.Low),
            RecentTickets = tickets
                .OrderByDescending(t => t.CreatedAt)
                .Take(5)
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
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Tickets(TicketStatus? status, TicketPriority? priority, string? assignee)
    {
        var query = context.Tickets.AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        if (assignee == "unassigned")
            query = query.Where(t => t.AssignedAdminId == null);
        else if (assignee == "me")
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            query = query.Where(t => t.AssignedAdminId == adminId);
        }

        var ticketEntities = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        // Load user names for display
        var userIds = ticketEntities
            .SelectMany(t => new[] { t.CreatorId, t.AssignedAdminId })
            .Where(id => id is not null)
            .Distinct()
            .ToList();

        var users = await context.Users
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u);

        var model = new AdminTicketListViewModel
        {
            FilterStatus = status,
            FilterPriority = priority,
            FilterAssignee = assignee,
            Tickets = ticketEntities.Select(t => new AdminTicketSummaryViewModel
            {
                Id = t.Id,
                Title = t.Title,
                Category = t.Category,
                Priority = t.Priority,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                CreatorName = GetDisplayName(users.GetValueOrDefault(t.CreatorId)),
                AssignedAdminName = t.AssignedAdminId is not null
                    ? GetDisplayName(users.GetValueOrDefault(t.AssignedAdminId))
                    : null
            })
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> TicketDetails(int id)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var ticket = await context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null)
            return NotFound();

        var creatorUser = await userManager.FindByIdAsync(ticket.CreatorId);
        var assignedAdmin = ticket.AssignedAdminId is not null
            ? await userManager.FindByIdAsync(ticket.AssignedAdminId)
            : null;

        var authorIds = ticket.Comments.Select(c => c.AuthorId).Distinct().ToList();
        var authors = await context.Users
            .Where(u => authorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u);

        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        var adminUserIds = adminRole is not null
            ? await context.UserRoles.Where(ur => ur.RoleId == adminRole.Id).Select(ur => ur.UserId).ToListAsync()
            : new List<string>();

        var model = new AdminTicketDetailsViewModel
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
            AssignedAdminId = ticket.AssignedAdminId,
            CurrentAdminId = adminId,
            AllowedTransitions = workflowService.GetAllowedTransitions(ticket.Status),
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, TicketStatus newStatus)
    {
        var ticket = await context.Tickets.FindAsync(id);

        if (ticket is null)
            return NotFound();

        if (!workflowService.CanTransition(ticket.Status, newStatus))
        {
            TempData["Error"] = $"Cannot transition from {ticket.Status} to {newStatus}.";
            return RedirectToAction(nameof(TicketDetails), new { id });
        }

        var oldStatus = ticket.Status;
        ticket.Status = newStatus;
        ticket.UpdatedAt = DateTime.UtcNow;

        // Add an automatic status-change comment
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var statusComment = new Comment
        {
            Content = $"Status changed from {oldStatus} to {newStatus}.",
            CreatedAt = DateTime.UtcNow,
            AuthorId = adminId,
            TicketId = id
        };
        context.Comments.Add(statusComment);

        await context.SaveChangesAsync();

        TempData["Success"] = $"Status updated to {newStatus}.";
        return RedirectToAction(nameof(TicketDetails), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignToMe(int id)
    {
        var ticket = await context.Tickets.FindAsync(id);

        if (ticket is null)
            return NotFound();

        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        ticket.AssignedAdminId = adminId;
        ticket.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Ticket assigned to you.";
        return RedirectToAction(nameof(TicketDetails), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unassign(int id)
    {
        var ticket = await context.Tickets.FindAsync(id);

        if (ticket is null)
            return NotFound();

        ticket.AssignedAdminId = null;
        ticket.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Ticket unassigned.";
        return RedirectToAction(nameof(TicketDetails), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var allUsers = await userManager.Users.ToListAsync();
        var userViewModels = new List<AdminUserViewModel>();

        foreach (var user in allUsers)
        {
            var roles = await userManager.GetRolesAsync(user);
            var ticketCount = await context.Tickets.CountAsync(t => t.CreatorId == user.Id);

            userViewModels.Add(new AdminUserViewModel
            {
                Id = user.Id,
                Email = user.Email ?? "—",
                FullName = GetDisplayName(user),
                Role = roles.Contains("Admin") ? "Admin" : "User",
                TicketCount = ticketCount
            });
        }

        var model = new AdminUserListViewModel
        {
            Users = userViewModels.OrderBy(u => u.Role).ThenBy(u => u.Email)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PromoteToAdmin(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
            return NotFound();

        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            await userManager.AddToRoleAsync(user, "Admin");
            TempData["Success"] = $"{GetDisplayName(user)} promoted to Admin.";
        }

        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DemoteToUser(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
            return NotFound();

        // Prevent self-demotion
        var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (user.Id == currentAdminId)
        {
            TempData["Error"] = "You cannot demote yourself.";
            return RedirectToAction(nameof(Users));
        }

        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            await userManager.RemoveFromRoleAsync(user, "Admin");
            TempData["Success"] = $"{GetDisplayName(user)} demoted to User.";
        }

        return RedirectToAction(nameof(Users));
    }

    private static string GetDisplayName(ApplicationUser? user)
    {
        if (user is null)
            return "Unknown";

        var fullName = $"{user.FirstName} {user.LastName}".Trim();
        return string.IsNullOrEmpty(fullName) ? user.Email ?? "Unknown" : fullName;
    }
}
