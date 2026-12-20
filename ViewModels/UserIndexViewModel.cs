namespace Internet_1.ViewModels;

public class UserIndexViewModel
{
    public string? Search { get; set; }
    public string? Role { get; set; }
    public int CurrentUserId { get; set; }
    public List<UserListItemViewModel> Users { get; set; } = new();
}
