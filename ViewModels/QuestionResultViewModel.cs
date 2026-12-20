using Internet_1.Models.Entities;

namespace Internet_1.ViewModels;

public class QuestionResultViewModel
{
    public int OrderNo { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int AnsweredCount { get; set; }
    public List<OptionResultViewModel> Options { get; set; } = new();
    public List<string> TextAnswers { get; set; } = new();
}
