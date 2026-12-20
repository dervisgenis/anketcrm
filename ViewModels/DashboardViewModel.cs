namespace Internet_1.ViewModels;

public class DashboardViewModel
{
    public int UserCount { get; set; }
    public int SurveyCount { get; set; }
    public int ActiveSurveyCount { get; set; }
    public int ResponseCount { get; set; }
    public int CategoryCount { get; set; }
    public int TodayResponseCount { get; set; }

    public List<SurveyListItemViewModel> RecentSurveys { get; set; } = new();
    public List<RecentResponseViewModel> RecentResponses { get; set; } = new();

    // Grafik verileri
    public List<string> ChartDays { get; set; } = new();
    public List<int> ChartResponseCounts { get; set; } = new();
    public List<string> CategoryNames { get; set; } = new();
    public List<int> CategorySurveyCounts { get; set; } = new();
}
