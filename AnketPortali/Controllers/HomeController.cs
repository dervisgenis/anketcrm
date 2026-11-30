using System.Diagnostics;
using AnketPortali.Models;
using AnketPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortali.Controllers;

public class HomeController : Controller
{
    private readonly ISurveyRepository _surveyRepository;

    public HomeController(ISurveyRepository surveyRepository)
    {
        _surveyRepository = surveyRepository;
    }

    public async Task<IActionResult> Index()
    {
        var surveys = await _surveyRepository.GetListAsync(isActive: true, take: 6);
        return View(surveys);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
