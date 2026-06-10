using Tickster.Core.Enums;

namespace Tickster.Web.ViewModels;

public class AdminTicketDetailsViewModel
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
    public string? AssignedAdminId { get; set; }
    public string CurrentAdminId { get; set; } = string.Empty;
    public IEnumerable<TicketStatus> AllowedTransitions { get; set; } = [];
    public IEnumerable<CommentViewModel> Comments { get; set; } = [];
}
