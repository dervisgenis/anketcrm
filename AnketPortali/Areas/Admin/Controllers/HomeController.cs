using AnketPortali.Models.Entities;
using AnketPortali.Repositories;
using AnketPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Areas.Admin.Controllers;

/// <summary>Yönetim paneli ana sayfası (Dashboard).</summary>
public class HomeController : AdminBaseController
{
    private readonly IUserRepository _userRepository;
    private readonly ISurveyRepository _surveyRepository;
    private readonly IRepository<SurveyResponse> _responseRepository;
    private readonly IRepository<Category> _categoryRepository;

    public HomeController(IUserRepository userRepository,
                          ISurveyRepository surveyRepository,
                          IRepository<SurveyResponse> responseRepository,
                          IRepository<Category> categoryRepository)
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
            RecentResponses = await _responseRepository.Query()
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .Select(r => new RecentResponseViewModel
                {
                    SurveyTitle = r.Survey.Title,
                    UserName = r.User != null ? r.User.FullName : "Anonim katılımcı",
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync()
        };

        // Son 7 günün günlük yanıt sayıları
        var daily = await _responseRepository.Query()
            .Where(r => r.CreatedAt >= since)
            .GroupBy(r => r.CreatedAt.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToListAsync();

        for (var d = since; d <= today; d = d.AddDays(1))
        {
            vm.ChartDays.Add(d.ToString("dd MMM"));
            vm.ChartResponseCounts.Add(daily.FirstOrDefault(x => x.Day == d)?.Count ?? 0);
        }

        // Kategorilere göre anket dağılımı
        var byCategory = await _categoryRepository.Query()
            .Select(c => new { c.Name, Count = c.Surveys.Count })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        vm.CategoryNames = byCategory.Select(x => x.Name).ToList();
        vm.CategorySurveyCounts = byCategory.Select(x => x.Count).ToList();

        return View(vm);
    }
}
