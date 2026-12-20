using System.ComponentModel.DataAnnotations;
using Internet_1.Models.Entities;

namespace Internet_1.ViewModels;

/// <summary>AJAX ile soru ekleme.</summary>
public class QuestionCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int SurveyId { get; set; }

    [Required(ErrorMessage = "Soru metni zorunludur.")]
    [StringLength(500, ErrorMessage = "Soru en fazla 500 karakter olabilir.")]
    public string Text { get; set; } = string.Empty;

    public QuestionType Type { get; set; } = QuestionType.SingleChoice;

    public bool IsRequired { get; set; } = true;

    /// <summary>Her satır bir seçenek.</summary>
    public string? OptionsText { get; set; }
}
