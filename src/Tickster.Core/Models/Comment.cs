namespace Tickster.Core.Models;

public class Comment
{
    public int Id { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }

    public required string AuthorId { get; set; }

    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
}
