using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Areas.Admin.Controllers;

/// <summary>Yönetim paneli ana sayfası (Dashboard).</summary>
public class HomeController : AdminBaseController
{
    private readonly IUserRepository _userRepository;
    private readonly ISurveyRepository _surveyRepository;
    private readonly ISurveyResponseRepository _responseRepository;
    private readonly ICategoryRepository _categoryRepository;

    public HomeController(IUserRepository userRepository,
                          ISurveyRepository surveyRepository,
                          ISurveyResponseRepository responseRepository,
                          ICategoryRepository categoryRepository)
    {
        _userRepository = userRepository;
        _surveyRepository = surveyRepository;
        _responseRepository = responseRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var since = today.AddDays(-6);

        var vm = new DashboardViewModel
        {
            UserCount = await _userRepository.CountAsync(),
            SurveyCount = await _surveyRepository.CountAsync(),
            ActiveSurveyCount = await _surveyRepository.CountAsync(s => s.IsActive),
            ResponseCount = await _responseRepository.CountAsync(),
            CategoryCount = await _categoryRepository.CountAsync(),
            TodayResponseCount = await _responseRepository.CountAsync(r => r.CreatedAt >= today),
            RecentSurveys = await _surveyRepository.GetListAsync(take: 5),
            RecentResponses = await _responseRepository.GetRecentAsync(6)
        };

        // Son 7 günün günlük yanıt sayıları
        var daily = await _responseRepository.GetDailyCountsAsync(since);
        for (var d = since; d <= today; d = d.AddDays(1))
        {
            vm.ChartDays.Add(d.ToString("dd MMM"));
            vm.ChartResponseCounts.Add(daily.TryGetValue(d, out var count) ? count : 0);
        }

        // Kategorilere göre anket dağılımı
        var byCategory = await _categoryRepository.GetSurveyCountsAsync();
        vm.CategoryNames = byCategory.Select(x => x.Name).ToList();
        vm.CategorySurveyCounts = byCategory.Select(x => x.Count).ToList();

        return View(vm);
    }
}
