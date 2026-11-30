namespace AnketPortali.ViewModels;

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

public class RecentResponseViewModel
{
    public string SurveyTitle { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UserListItemViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SurveyCount { get; set; }
    public int ResponseCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class UserIndexViewModel
{
    public string? Search { get; set; }
    public string? Role { get; set; }
    public int CurrentUserId { get; set; }
    public List<UserListItemViewModel> Users { get; set; } = new();
}
