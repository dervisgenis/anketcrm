namespace Internet_1.Models.Entities;

/// <summary>Sistemdeki roller (AspNetRoles tablosunda tutulur).</summary>
public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Moderator = "Moderator";
    public const string User = "User";

    /// <summary>Yönetim paneline girebilen roller.</summary>
    public const string PanelRoles = Admin + "," + Moderator;

    /// <summary>Uygulama açılırken oluşturulan sistem rolleri.</summary>
    public static readonly string[] SystemRoles = { Admin, Moderator, User };

    public static string DisplayName(string? role) => role switch
    {
        Admin => "Yönetici",
        Moderator => "Moderatör",
        User => "Üye",
        _ => role ?? ""
    };
}
