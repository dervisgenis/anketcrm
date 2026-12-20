namespace Internet_1.ViewModels;

/// <summary>Kullanıcıya rol atama penceresindeki bir onay kutusu.</summary>
public class UserRoleOptionViewModel
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool Selected { get; set; }
}
