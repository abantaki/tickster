using Tickster.Core.Enums;

namespace Tickster.Web.Services;

public class TicketWorkflowService
{
    private static readonly Dictionary<TicketStatus, TicketStatus[]> AllowedTransitions = new()
    {
        [TicketStatus.Open] = [TicketStatus.InProgress],
        [TicketStatus.InProgress] = [TicketStatus.Resolved],
        [TicketStatus.Resolved] = [TicketStatus.Closed, TicketStatus.Open],
        [TicketStatus.Closed] = []
    };

    public bool CanTransition(TicketStatus current, TicketStatus next) =>
        AllowedTransitions.TryGetValue(current, out var allowed) && allowed.Contains(next);

    public IEnumerable<TicketStatus> GetAllowedTransitions(TicketStatus current) =>
        AllowedTransitions.TryGetValue(current, out var allowed) ? allowed : [];
}
