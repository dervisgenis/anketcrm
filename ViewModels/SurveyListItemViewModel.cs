
namespace Internet_1.ViewModels;

/// <summary>Anket listelerinde bir satır.</summary>
public class SurveyListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int QuestionCount { get; set; }
    public int ResponseCount { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EndDate { get; set; }
}
