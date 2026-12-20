using Internet_1.Models.Entities;

namespace Internet_1.ViewModels;

/// <summary>Doldurma formundaki bir soru ve kullanıcının cevabı.</summary>
public class FillQuestionViewModel
{
    public int Id { get; set; }
    public int OrderNo { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public bool IsRequired { get; set; }
    public List<FillOptionViewModel> Options { get; set; } = new();

    // Formdan gelen cevaplar
    public int? SelectedOptionId { get; set; }                 // tek seçim
    public List<int> SelectedOptionIds { get; set; } = new();  // çoklu seçim
    public string? TextAnswer { get; set; }                    // açık uçlu

    public string? Error { get; set; }
}
