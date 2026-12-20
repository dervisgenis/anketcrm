using Microsoft.AspNetCore.Mvc.Rendering;

namespace Internet_1.ViewModels;

/// <summary>Admin anket listesi + filtreler.</summary>
public class SurveyIndexViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Status { get; set; }   // "active" | "passive" | null
    public List<SurveyListItemViewModel> Surveys { get; set; } = new();
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}
