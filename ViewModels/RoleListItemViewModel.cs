namespace Internet_1.ViewModels;

/// <summary>Roller sayfasındaki bir satır.</summary>
public class RoleListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int UserCount { get; set; }
    public bool IsSystemRole { get; set; }
}
