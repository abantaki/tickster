using Tickster.Core.Enums;

namespace Tickster.Web.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalTickets { get; set; }
    public int OpenTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int ResolvedTickets { get; set; }
    public int ClosedTickets { get; set; }

    public int CriticalTickets { get; set; }
    public int HighTickets { get; set; }
    public int MediumTickets { get; set; }
    public int LowTickets { get; set; }

    public IEnumerable<TicketSummaryViewModel> RecentTickets { get; set; } = [];
}
