using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickster.Core.Models;
using Tickster.Web.Data;
using Tickster.Web.ViewModels;

namespace Tickster.Web.Controllers;

[Authorize]
public class CommentsController(ApplicationDbContext context) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CommentCreateViewModel model, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Comment cannot be empty.";
            return RedirectBack(model.TicketId, returnUrl);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");

        var ticket = await context.Tickets.FindAsync(model.TicketId);

        if (ticket is null)
            return NotFound();

        // Only creator or admin can comment
        if (ticket.CreatorId != userId && !isAdmin)
            return Forbid();

        var comment = new Comment
        {
            Content = model.Content,
            CreatedAt = DateTime.UtcNow,
            AuthorId = userId,
            TicketId = model.TicketId
        };

        context.Comments.Add(comment);
        await context.SaveChangesAsync();

        TempData["Success"] = "Comment added.";
        return RedirectBack(model.TicketId, returnUrl);
    }

    private IActionResult RedirectBack(int ticketId, string? returnUrl)
    {
        if (returnUrl == "admin")
            return RedirectToAction("TicketDetails", "Admin", new { id = ticketId });

        return RedirectToAction("Details", "Tickets", new { id = ticketId });
    }
}
