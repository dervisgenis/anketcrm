using AnketPortali.Helpers;
using AnketPortali.Models.Entities;
using AnketPortali.Repositories;
using AnketPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AnketPortali.Areas.Admin.Controllers;

/// <summary>Anket yönetimi: listeleme, ekleme, düzenleme, silme, sonuçlar.</summary>
public class SurveyController : AdminBaseController
{
    private readonly ISurveyRepository _surveyRepository;
    private readonly IRepository<Category> _categoryRepository;

    public SurveyController(ISurveyRepository surveyRepository, IRepository<Category> categoryRepository)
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

        var vm = new SurveyIndexViewModel
        {
            Search = search,
            CategoryId = categoryId,
            Status = status,
            Surveys = await _surveyRepository.GetListAsync(search, categoryId, isActive),
            Categories = await GetCategorySelectListAsync(categoryId, onlyActive: false)
        };

        return View(vm);
    }

    // GET: /Admin/Survey/Create
    public async Task<IActionResult> Create()
    {
        var vm = new SurveyFormViewModel
        {
            EndDate = DateTime.Today.AddMonths(1),
            Categories = await GetCategorySelectListAsync(null)
        };
        return View(vm);
    }

    // POST: /Admin/Survey/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SurveyFormViewModel model)
    {
        if (model.EndDate.HasValue && model.EndDate.Value.Date < DateTime.Today)
            ModelState.AddModelError(nameof(model.EndDate), "Bitiş tarihi bugünden önce olamaz.");

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategorySelectListAsync(model.CategoryId);
            return View(model);
        }

        var survey = new Survey
        {
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            CategoryId = model.CategoryId,
            UserId = User.GetUserId(),
            IsActive = model.IsActive,
            AllowAnonymous = model.AllowAnonymous,
            EndDate = model.EndDate
        };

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

        var vm = new SurveyFormViewModel
        {
            Id = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            CategoryId = survey.CategoryId,
            IsActive = survey.IsActive,
            AllowAnonymous = survey.AllowAnonymous,
            EndDate = survey.EndDate,
            Categories = await GetCategorySelectListAsync(survey.CategoryId)
        };
        return View(vm);
    }

    // POST: /Admin/Survey/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SurveyFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategorySelectListAsync(model.CategoryId);
            return View(model);
        }

        var survey = await _surveyRepository.GetByIdAsync(id);
        if (survey == null) return NotFound();

        survey.Title = model.Title.Trim();
        survey.Description = model.Description?.Trim();
        survey.CategoryId = model.CategoryId;
        survey.IsActive = model.IsActive;
        survey.AllowAnonymous = model.AllowAnonymous;
        survey.EndDate = model.EndDate;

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

        return View(new SurveyQuestionsViewModel
        {
            SurveyId = survey.Id,
            SurveyTitle = survey.Title,
            CategoryName = survey.Category.Name,
            IsActive = survey.IsActive,
            ResponseCount = survey.Responses.Count
        });
    }

    // GET: /Admin/Survey/Results/5
    public async Task<IActionResult> Results(int id)
    {
        var survey = await _surveyRepository.GetWithResultsAsync(id);
        if (survey == null) return NotFound();

        var vm = new SurveyResultViewModel
        {
            SurveyId = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            CategoryName = survey.Category.Name,
            OwnerName = survey.User.FullName,
            IsActive = survey.IsActive,
            TotalResponses = survey.Responses.Count,
            AnonymousResponses = survey.Responses.Count(r => r.UserId == null),
            LastResponseAt = survey.Responses.OrderByDescending(r => r.CreatedAt).Select(r => (DateTime?)r.CreatedAt).FirstOrDefault(),
            Questions = survey.Questions.OrderBy(q => q.OrderNo).Select(q =>
            {
                var answered = q.Answers.Select(a => a.SurveyResponseId).Distinct().Count();
                return new QuestionResultViewModel
                {
                    OrderNo = q.OrderNo,
                    Text = q.Text,
                    Type = q.Type,
                    AnsweredCount = answered,
                    Options = q.Options.OrderBy(o => o.OrderNo).Select(o => new OptionResultViewModel
                    {
                        Text = o.Text,
                        Count = o.Answers.Count,
                        Percentage = answered == 0 ? 0 : Math.Round(o.Answers.Count * 100.0 / answered, 1)
                    }).ToList(),
                    TextAnswers = q.Answers
                        .Where(a => !string.IsNullOrWhiteSpace(a.TextValue))
                        .OrderByDescending(a => a.CreatedAt)
                        .Select(a => a.TextValue!)
                        .ToList()
                };
            }).ToList(),
            Responses = survey.Responses.OrderByDescending(r => r.CreatedAt).Take(25).Select(r => new ResponseItemViewModel
            {
                Id = r.Id,
                UserName = r.User?.FullName ?? "Anonim",
                IpAddress = r.IpAddress,
                AnswerCount = r.Answers.Count,
                CreatedAt = r.CreatedAt
            }).ToList()
        };

        return View(vm);
    }

    // POST: /Admin/Survey/ToggleActive  (AJAX)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var survey = await _surveyRepository.GetByIdAsync(id);
        if (survey == null) return JsonError("Anket bulunamadı.");

        survey.IsActive = !survey.IsActive;
        _surveyRepository.Update(survey);
        await _surveyRepository.SaveAsync();

        return JsonSuccess(survey.IsActive ? "Anket yayına alındı." : "Anket yayından kaldırıldı.",
                           new { isActive = survey.IsActive });
    }

    // POST: /Admin/Survey/Delete  (AJAX)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _surveyRepository.AnyAsync(s => s.Id == id))
            return JsonError("Anket bulunamadı.");

        await _surveyRepository.DeleteWithDetailsAsync(id);
        return JsonSuccess("Anket ve tüm yanıtları silindi.");
    }

    // ---------------------------------------------------------------

    private async Task<IEnumerable<SelectListItem>> GetCategorySelectListAsync(int? selectedId, bool onlyActive = true)
    {
        System.Linq.Expressions.Expression<Func<Category, bool>>? filter = null;
        if (onlyActive)
            filter = c => c.IsActive || c.Id == selectedId;

        var categories = await _categoryRepository.GetAllAsync(filter);

        return categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == selectedId))
            .ToList();
    }
}
