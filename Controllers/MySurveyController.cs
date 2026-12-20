using Internet_1.Helpers;
using Internet_1.Hubs;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Internet_1.Controllers;

/// <summary>
/// "Anketlerim": giriş yapmış kullanıcının kendi anketlerini oluşturduğu ve yönettiği sayfalar.
/// Her işlemde anketin bu kullanıcıya ait olup olmadığı kontrol edilir.
/// </summary>
[Authorize]
public class MySurveyController : BaseController
{
    private readonly ISurveyRepository _surveyRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IQuestionOptionRepository _optionRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly IHubContext<AdminHub> _adminHub;

    public MySurveyController(ISurveyRepository surveyRepository,
                              ICategoryRepository categoryRepository,
                              IQuestionRepository questionRepository,
                              IQuestionOptionRepository optionRepository,
                              IAnswerRepository answerRepository,
                              IHubContext<AdminHub> adminHub)
    {
        _surveyRepository = surveyRepository;
        _categoryRepository = categoryRepository;
        _questionRepository = questionRepository;
        _optionRepository = optionRepository;
        _answerRepository = answerRepository;
        _adminHub = adminHub;
    }

    private int CurrentUserId => User.GetUserId();

    // ===================== ANKETLER =====================

    // GET: /MySurvey
    public async Task<IActionResult> Index() =>
        View(await _surveyRepository.GetListAsync(userId: CurrentUserId));

    // GET: /MySurvey/Create
    public async Task<IActionResult> Create()
    {
        var model = new SurveyFormViewModel { EndDate = DateTime.Today.AddMonths(1) };
        return await FormView(model);
    }

    // POST: /MySurvey/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SurveyFormViewModel model)
    {
        if (!ModelState.IsValid)
            return await FormView(model);

        var survey = model.ToSurvey(CurrentUserId);
        await _surveyRepository.AddAsync(survey);
        await _surveyRepository.SaveAsync();

        // SignalR: yönetim paneline "yeni anket" bildirimi
        await _adminHub.Clients.All.SendAsync("NewSurvey", new
        {
            title = survey.Title,
            ownerName = User.GetFullName(),
            time = DateTime.Now.ToString("HH:mm")
        });

        TempData["Success"] = "Anketiniz oluşturuldu. Şimdi sorularınızı ekleyin.";
        return RedirectToAction(nameof(Questions), new { id = survey.Id });
    }

    // GET: /MySurvey/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var survey = await GetOwnSurveyAsync(id);
        if (survey == null) return NotFound();

        return await FormView(survey.ToFormViewModel());
    }

    // POST: /MySurvey/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SurveyFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var survey = await GetOwnSurveyAsync(id);
        if (survey == null) return NotFound();

        if (!ModelState.IsValid)
            return await FormView(model);

        model.ApplyTo(survey);
        _surveyRepository.Update(survey);
        await _surveyRepository.SaveAsync();

        TempData["Success"] = "Anket bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // [AJAX] POST: /MySurvey/ToggleActive
    // Çağıran: Views/MySurvey/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var survey = await GetOwnSurveyAsync(id);
        if (survey == null) return JsonError("Anket bulunamadı.");

        survey.IsActive = !survey.IsActive;
        _surveyRepository.Update(survey);
        await _surveyRepository.SaveAsync();

        return JsonSuccess(survey.IsActive ? "Anket yayına alındı." : "Anket yayından kaldırıldı.");
    }

    // [AJAX] POST: /MySurvey/Delete
    // Çağıran: Views/MySurvey/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await GetOwnSurveyAsync(id) == null) return JsonError("Anket bulunamadı.");

        await _surveyRepository.DeleteWithDetailsAsync(id);
        return JsonSuccess("Anket ve tüm yanıtları silindi.");
    }

    // GET: /MySurvey/Results/5
    public async Task<IActionResult> Results(int id)
    {
        var survey = await _surveyRepository.GetWithResultsAsync(id);
        if (survey == null || survey.UserId != CurrentUserId) return NotFound();

        return View(SurveyResultBuilder.Build(survey));
    }

    // ===================== SORULAR =====================

    // GET: /MySurvey/Questions/5  (sorular AJAX ile yönetilir)
    public async Task<IActionResult> Questions(int id)
    {
        var survey = await _surveyRepository.GetWithCategoryAsync(id);
        if (survey == null || survey.UserId != CurrentUserId) return NotFound();

        return View(survey.ToQuestionsViewModel());
    }

    // [AJAX] GET: /MySurvey/QuestionList?surveyId=5
    // Çağıran: Views/MySurvey/Questions.cshtml → $.ajax  |  Cevap: partial view (HTML)
    [HttpGet]
    public async Task<IActionResult> QuestionList(int surveyId)
    {
        if (await GetOwnSurveyAsync(surveyId) == null) return NotFound();

        var questions = await _questionRepository.GetBySurveyAsync(surveyId);
        return PartialView("_QuestionList", questions);
    }

    // [AJAX] POST: /MySurvey/AddQuestion
    // Çağıran: Views/MySurvey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddQuestion(QuestionCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return JsonError(FirstModelError());

        if (await GetOwnSurveyAsync(model.SurveyId) == null)
            return JsonError("Anket bulunamadı.");

        if (model.Type != QuestionType.Text && model.GetOptions().Count < 2)
            return JsonError("Seçmeli sorular için en az 2 seçenek giriniz (her satıra bir seçenek).");

        var orderNo = await _questionRepository.GetNextOrderAsync(model.SurveyId);
        await _questionRepository.AddAsync(model.ToQuestion(orderNo));
        await _questionRepository.SaveAsync();

        return JsonSuccess("Soru eklendi.");
    }

    // [AJAX] POST: /MySurvey/DeleteQuestion
    // Çağıran: Views/MySurvey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQuestion(int id)
    {
        var question = await GetOwnQuestionAsync(id);
        if (question == null) return JsonError("Soru bulunamadı.");

        var answerCount = await _answerRepository.CountByQuestionAsync(id);
        await _questionRepository.DeleteWithAnswersAsync(id);
        await _questionRepository.ReorderAsync(question.SurveyId);

        return JsonSuccess(answerCount > 0 ? $"Soru ve {answerCount} cevap silindi." : "Soru silindi.");
    }

    // [AJAX] POST: /MySurvey/ToggleRequired
    // Çağıran: Views/MySurvey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRequired(int id)
    {
        var question = await GetOwnQuestionAsync(id);
        if (question == null) return JsonError("Soru bulunamadı.");

        question.IsRequired = !question.IsRequired;
        _questionRepository.Update(question);
        await _questionRepository.SaveAsync();

        return JsonSuccess(question.IsRequired ? "Soru zorunlu yapıldı." : "Soru isteğe bağlı yapıldı.");
    }

    // [AJAX] POST: /MySurvey/AddOption
    // Çağıran: Views/MySurvey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddOption(OptionCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return JsonError(FirstModelError());

        var question = await GetOwnQuestionAsync(model.QuestionId);
        if (question == null) return JsonError("Soru bulunamadı.");
        if (question.Type == QuestionType.Text) return JsonError("Açık uçlu sorulara seçenek eklenemez.");

        await _optionRepository.AddAsync(new QuestionOption
        {
            QuestionId = question.Id,
            Text = model.Text.Trim(),
            OrderNo = await _optionRepository.GetNextOrderAsync(question.Id)
        });
        await _optionRepository.SaveAsync();

        return JsonSuccess("Seçenek eklendi.");
    }

    // [AJAX] POST: /MySurvey/DeleteOption
    // Çağıran: Views/MySurvey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOption(int id)
    {
        if (await _optionRepository.GetOwnerIdAsync(id) != CurrentUserId)
            return JsonError("Seçenek bulunamadı.");

        var option = await _optionRepository.GetByIdAsync(id);
        if (await _optionRepository.CountByQuestionAsync(option!.QuestionId) <= 2)
            return JsonError("Seçmeli bir soruda en az 2 seçenek bulunmalıdır.");

        var answerCount = await _answerRepository.CountByOptionAsync(id);
        await _optionRepository.DeleteWithAnswersAsync(id);

        return JsonSuccess(answerCount > 0 ? $"Seçenek ve {answerCount} cevap silindi." : "Seçenek silindi.");
    }

    // ===================== YARDIMCI METOTLAR =====================

    // Anket bu kullanıcıya aitse döner, değilse null
    private async Task<Survey?> GetOwnSurveyAsync(int id)
    {
        var survey = await _surveyRepository.GetByIdAsync(id);
        return survey?.UserId == CurrentUserId ? survey : null;
    }

    // Soru bu kullanıcının anketine aitse döner, değilse null
    private async Task<Question?> GetOwnQuestionAsync(int id)
    {
        if (await _questionRepository.GetOwnerIdAsync(id) != CurrentUserId) return null;
        return await _questionRepository.GetByIdAsync(id);
    }

    // Create ve Edit formlarını kategori listesiyle birlikte gösterir
    private async Task<IActionResult> FormView(SurveyFormViewModel model)
    {
        var categories = await _categoryRepository.GetForSelectAsync(onlyActive: true, model.CategoryId);
        model.Categories = categories.ToSelectList(model.CategoryId);
        return View(model);
    }
}
