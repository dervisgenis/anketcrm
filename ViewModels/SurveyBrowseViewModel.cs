using Internet_1.Models.Entities;

namespace Internet_1.ViewModels;

/// <summary>Genel "Anketler" sayfası: arama, kategori filtresi, liste.</summary>
public class SurveyBrowseViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public List<SurveyListItemViewModel> Surveys { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}
