namespace Tickster.Web.ViewModels;

public class AdminUserListViewModel
{
    public IEnumerable<AdminUserViewModel> Users { get; set; } = [];
}

public class AdminUserViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int TicketCount { get; set; }
}
