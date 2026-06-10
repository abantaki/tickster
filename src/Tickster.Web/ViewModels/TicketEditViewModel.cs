using System.ComponentModel.DataAnnotations;
using Tickster.Core.Enums;

namespace Tickster.Web.ViewModels;

public class TicketEditViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(4000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Category")]
    public TicketCategory Category { get; set; }

    [Display(Name = "Priority")]
    public TicketPriority Priority { get; set; }

    public TicketStatus Status { get; set; }
}
