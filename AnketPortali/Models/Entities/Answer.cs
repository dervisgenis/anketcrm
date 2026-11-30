using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models.Entities;

/// <summary>
/// Bir yanıt oturumundaki tek bir sorunun cevabı.
/// Seçmeli sorularda QuestionOptionId, metin sorularında TextValue doludur.
/// Çoktan seçmeli sorularda her seçilen şık için ayrı satır tutulur.
/// </summary>
public class Answer : BaseEntity
{
    public int SurveyResponseId { get; set; }
    public SurveyResponse SurveyResponse { get; set; } = null!;

    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;

    public int? QuestionOptionId { get; set; }
    public QuestionOption? QuestionOption { get; set; }

    [MaxLength(2000)]
    public string? TextValue { get; set; }
}
