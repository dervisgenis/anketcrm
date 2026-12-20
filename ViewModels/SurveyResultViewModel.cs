
namespace Internet_1.ViewModels;

/// <summary>Anket sonuç raporu.</summary>
public class SurveyResultViewModel
{
    public int SurveyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int TotalResponses { get; set; }
    public int AnonymousResponses { get; set; }
    public DateTime? LastResponseAt { get; set; }
    public List<QuestionResultViewModel> Questions { get; set; } = new();
    public List<ResponseItemViewModel> Responses { get; set; } = new();
}
