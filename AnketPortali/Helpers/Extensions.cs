using System.Security.Claims;
using AnketPortali.Models.Entities;

namespace AnketPortali.Helpers;

public static class Extensions
{
    /// <summary>Oturum açmış kullanıcının veritabanı Id'si.</summary>
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : 0;
    }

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
