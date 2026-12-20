
namespace Internet_1.ViewModels;

/// <summary>Soru yönetim sayfası.</summary>
public class SurveyQuestionsViewModel
{
    public int SurveyId { get; set; }
    public string SurveyTitle { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int ResponseCount { get; set; }
}
