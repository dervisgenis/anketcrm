using Internet_1.Helpers;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Areas.Admin.Controllers;

/// <summary>Anket yönetimi: listeleme, ekleme, düzenleme, silme, sonuçlar.</summary>
public class SurveyController : AdminBaseController
{
    private readonly ISurveyRepository _surveyRepository;
    private readonly ICategoryRepository _categoryRepository;

    public SurveyController(ISurveyRepository surveyRepository, ICategoryRepository categoryRepository)
    {
        _surveyRepository = surveyRepository;
        _categoryRepository = categoryRepository;
    }

    // GET: /Admin/Survey
    public async Task<IActionResult> Index(string? search, int? categoryId, string? status)
    {
        bool? isActive = status switch
        {
            "active" => true,
            "passive" => false,
            _ => null
        };

        var categories = await _categoryRepository.GetForSelectAsync(onlyActive: false, categoryId);

        return View(new SurveyIndexViewModel
        {
            Search = search,
            CategoryId = categoryId,
            Status = status,
            Surveys = await _surveyRepository.GetListAsync(search, categoryId, isActive),
            Categories = categories.ToSelectList(categoryId)
        });
    }

    // GET: /Admin/Survey/Create
    public async Task<IActionResult> Create()
    {
        var model = new SurveyFormViewModel { EndDate = DateTime.Today.AddMonths(1) };
        return await FormView(model);
    }

    // POST: /Admin/Survey/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SurveyFormViewModel model)
    {
        if (!ModelState.IsValid)
            return await FormView(model);

        var survey = model.ToSurvey(User.GetUserId());
        await _surveyRepository.AddAsync(survey);
        await _surveyRepository.SaveAsync();

        TempData["Success"] = "Anket oluşturuldu. Şimdi soruları ekleyebilirsiniz.";
        return RedirectToAction(nameof(Questions), new { id = survey.Id });
    }

    // GET: /Admin/Survey/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var survey = await _surveyRepository.GetByIdAsync(id);
        if (survey == null) return NotFound();

        return await FormView(survey.ToFormViewModel());
    }

    // POST: /Admin/Survey/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SurveyFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var survey = await _surveyRepository.GetByIdAsync(id);
        if (survey == null) return NotFound();

        if (!ModelState.IsValid)
            return await FormView(model);

        model.ApplyTo(survey);
        _surveyRepository.Update(survey);
        await _surveyRepository.SaveAsync();

        TempData["Success"] = "Anket bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Survey/Questions/5  (sorular AJAX ile yönetilir)
    public async Task<IActionResult> Questions(int id)
    {
        var survey = await _surveyRepository.GetWithCategoryAsync(id);
        if (survey == null) return NotFound();

        return View(survey.ToQuestionsViewModel());
    }

    // GET: /Admin/Survey/Results/5
    public async Task<IActionResult> Results(int id)
    {
        var survey = await _surveyRepository.GetWithResultsAsync(id);
        if (survey == null) return NotFound();

        return View(SurveyResultBuilder.Build(survey));
    }

    // [AJAX] POST: /Admin/Survey/ToggleActive
    // Çağıran: Views/Survey/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var survey = await _surveyRepository.GetByIdAsync(id);
        if (survey == null) return JsonError("Anket bulunamadı.");

        survey.IsActive = !survey.IsActive;
        _surveyRepository.Update(survey);
        await _surveyRepository.SaveAsync();

        return JsonSuccess(survey.IsActive ? "Anket yayına alındı." : "Anket yayından kaldırıldı.");
    }

    // [AJAX] POST: /Admin/Survey/Delete
    // Çağıran: Views/Survey/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _surveyRepository.AnyAsync(s => s.Id == id))
            return JsonError("Anket bulunamadı.");

        await _surveyRepository.DeleteWithDetailsAsync(id);
        return JsonSuccess("Anket ve tüm yanıtları silindi.");
    }

    // Create ve Edit formlarını kategori listesiyle birlikte gösterir
    private async Task<IActionResult> FormView(SurveyFormViewModel model)
    {
        var categories = await _categoryRepository.GetForSelectAsync(onlyActive: true, model.CategoryId);
        model.Categories = categories.ToSelectList(model.CategoryId);
        return View(model);
    }
}
