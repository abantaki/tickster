using Tickster.Core.Enums;

namespace Tickster.Web.ViewModels;

public class AdminTicketListViewModel
{
    public IEnumerable<AdminTicketSummaryViewModel> Tickets { get; set; } = [];
    public TicketStatus? FilterStatus { get; set; }
    public TicketPriority? FilterPriority { get; set; }
    public string? FilterAssignee { get; set; }
}

public class AdminTicketSummaryViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public string? AssignedAdminName { get; set; }
}
