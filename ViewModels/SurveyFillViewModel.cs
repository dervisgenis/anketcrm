
namespace Internet_1.ViewModels;

/// <summary>Anket doldurma formu.</summary>
public class SurveyFillViewModel
{
    public int SurveyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime? EndDate { get; set; }

    /// <summary>Anket yanıt kabul etmiyorsa nedeni (kapalı, süresi dolmuş, zaten yanıtlanmış).</summary>
    public string? ClosedReason { get; set; }

    public List<FillQuestionViewModel> Questions { get; set; } = new();
}
