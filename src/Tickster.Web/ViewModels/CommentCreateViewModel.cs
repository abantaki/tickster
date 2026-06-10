using System.ComponentModel.DataAnnotations;

namespace Tickster.Web.ViewModels;

public class CommentCreateViewModel
{
    public int TicketId { get; set; }

    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Content { get; set; } = string.Empty;
}
