using Tickster.Core.Enums;

namespace Tickster.Web.ViewModels;

public class TicketListViewModel
{
    public IEnumerable<TicketSummaryViewModel> Tickets { get; set; } = [];
    public TicketStatus? FilterStatus { get; set; }
    public TicketPriority? FilterPriority { get; set; }
}

public class TicketSummaryViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
