using System.Diagnostics;
using Internet_1.Models;
using Internet_1.Repositories.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Controllers;

public class HomeController : Controller
{
    private readonly ISurveyRepository _surveyRepository;
    private readonly ICategoryRepository _categoryRepository;

    public HomeController(ISurveyRepository surveyRepository, ICategoryRepository categoryRepository)
    {
        _surveyRepository = surveyRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index()
    {
        // Kategori kısayolları
        ViewBag.Categories = await _categoryRepository.GetForSelectAsync(onlyActive: true, selectedId: null);

        // Yayında ve süresi dolmamış son 6 anket
        var surveys = await _surveyRepository.GetListAsync(onlyOpen: true, take: 6);
        return View(surveys);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
