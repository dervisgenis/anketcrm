using System.Security.Claims;
using Internet_1.Models.Entities;

namespace Internet_1.Helpers;

public static class Extensions
{
    /// <summary>Oturum açmış kullanıcının veritabanı Id'si (Identity NameIdentifier claim'i).</summary>
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : 0;
    }

    /// <summary>Giriş yapılmışsa kullanıcının Id'si, yapılmamışsa null.</summary>
    public static int? GetUserIdOrNull(this ClaimsPrincipal principal) =>
        principal.Identity?.IsAuthenticated == true ? principal.GetUserId() : null;

    /// <summary>Oturum açmış kullanıcının ad soyadı (AppClaimsPrincipalFactory'nin eklediği claim).</summary>
    public static string GetFullName(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(AppClaimsPrincipalFactory.FullNameClaim)
        ?? principal.Identity?.Name
        ?? "";

    /// <summary>Yönetim paneline girebilir mi? (Admin veya Moderatör)</summary>
    public static bool CanUsePanel(this ClaimsPrincipal principal) =>
        principal.IsInRole(UserRoles.Admin) || principal.IsInRole(UserRoles.Moderator);

    public static string ToDisplayName(this QuestionType type) => type switch
    {
        QuestionType.SingleChoice => "Tek Seçim",
        QuestionType.MultipleChoice => "Çoklu Seçim",
        QuestionType.Text => "Açık Uçlu",
        _ => type.ToString()
    };

    public static string ToIcon(this QuestionType type) => type switch
    {
        QuestionType.SingleChoice => "bi-record-circle",
        QuestionType.MultipleChoice => "bi-check2-square",
        QuestionType.Text => "bi-textarea-t",
        _ => "bi-question-circle"
    };
}
