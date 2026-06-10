using Tickster.Core.Enums;

namespace Tickster.Core.Models;

public class Ticket
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TicketCategory Category { get; set; }
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public required string CreatorId { get; set; }
    public string? AssignedAdminId { get; set; }

    public ICollection<Comment> Comments { get; set; } = [];
}
