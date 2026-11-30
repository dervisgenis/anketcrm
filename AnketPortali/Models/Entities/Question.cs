using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models.Entities;

public class Question : BaseEntity
{
    public int SurveyId { get; set; }
    public Survey Survey { get; set; } = null!;

    [Required, MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    public QuestionType Type { get; set; } = QuestionType.SingleChoice;

    public int OrderNo { get; set; }

    public bool IsRequired { get; set; } = true;

    public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}

public enum QuestionType
{
    SingleChoice = 1,
    MultipleChoice = 2,
    Text = 3
}
