using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models.Entities;

public class QuestionOption : BaseEntity
{
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;

    [Required, MaxLength(250)]
    public string Text { get; set; } = string.Empty;

    public int OrderNo { get; set; }

    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
