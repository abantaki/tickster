using Tickster.Core.Enums;

namespace Tickster.Web.ViewModels;

public class TicketDetailsViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public string? AssignedAdminName { get; set; }
    public bool IsCreator { get; set; }
    public bool CanEdit { get; set; }
    public IEnumerable<CommentViewModel> Comments { get; set; } = [];
}

public class CommentViewModel
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
}
