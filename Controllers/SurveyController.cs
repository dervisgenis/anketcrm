using Internet_1.Helpers;
using Internet_1.Hubs;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Internet_1.Controllers;

/// <summary>
/// Genel arayüz: yayındaki anketleri listeleme ve anket doldurma.
/// </summary>
public class SurveyController : Controller
{
    private readonly ISurveyRepository _surveyRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ISurveyResponseRepository _responseRepository;
    private readonly IHubContext<AdminHub> _adminHub;

    public SurveyController(ISurveyRepository surveyRepository,
                            ICategoryRepository categoryRepository,
                            ISurveyResponseRepository responseRepository,
                            IHubContext<AdminHub> adminHub)
    {
        _surveyRepository = surveyRepository;
        _categoryRepository = categoryRepository;
        _responseRepository = responseRepository;
        _adminHub = adminHub;
    }

    private string? IpAddress => HttpContext.Connection.RemoteIpAddress?.ToString();

    // GET: /Survey  →  yayındaki anketler (arama + kategori filtresi)
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        return View(new SurveyBrowseViewModel
        {
            Search = search,
            CategoryId = categoryId,
            Surveys = await _surveyRepository.GetListAsync(search, categoryId, onlyOpen: true),
            Categories = await _categoryRepository.GetForSelectAsync(onlyActive: true, selectedId: null)
        });
    }

    // GET: /Survey/Fill/5  →  anket doldurma formu
    public async Task<IActionResult> Fill(int id)
    {
        var survey = await _surveyRepository.GetForFillAsync(id);
        if (survey == null) return NotFound();

        // Üye girişi zorunlu anket → giriş sayfasına yönlendir
        if (!survey.AllowAnonymous && User.Identity?.IsAuthenticated != true)
            return Challenge();

        var vm = ToFillViewModel(survey);
        vm.ClosedReason = await GetClosedReasonAsync(survey);
        return View(vm);
    }

    // POST: /Survey/Fill/5  →  cevapları kaydet
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fill(int id, SurveyFillViewModel model)
    {
        var survey = await _surveyRepository.GetForFillAsync(id);
        if (survey == null) return NotFound();

        if (!survey.AllowAnonymous && User.Identity?.IsAuthenticated != true)
            return Challenge();

        var vm = ToFillViewModel(survey);
        vm.ClosedReason = await GetClosedReasonAsync(survey);
        if (vm.ClosedReason != null)
            return View(vm);

        var response = new SurveyResponse
        {
            SurveyId = survey.Id,
            UserId = User.GetUserIdOrNull(),
            IpAddress = IpAddress
        };

        var isValid = ReadAnswers(vm, model.Questions, response);
        if (!isValid)
        {
            ViewBag.FormError = "Lütfen zorunlu soruları yanıtlayın.";
            return View(vm);
        }

        await _responseRepository.AddAsync(response);
        await _responseRepository.SaveAsync();

        // SignalR: yönetim paneline "yeni yanıt" bildirimi
        await _adminHub.Clients.All.SendAsync("NewResponse", new
        {
            surveyId = survey.Id,
            surveyTitle = survey.Title,
            userName = response.UserId.HasValue ? User.GetFullName() : "Anonim katılımcı",
            time = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
        });

        return RedirectToAction(nameof(ThankYou), new { id = survey.Id });
    }

    // GET: /Survey/ThankYou/5
    public async Task<IActionResult> ThankYou(int id)
    {
        var survey = await _surveyRepository.GetByIdAsync(id);
        if (survey == null) return NotFound();
        return View(survey);
    }

    // ===================== YARDIMCI METOTLAR =====================

    // Formdan gelen cevapları okur, geçerli olanları response.Answers'a ekler.
    // Zorunlu sorulardan biri boşsa false döner.
    private static bool ReadAnswers(SurveyFillViewModel vm, List<FillQuestionViewModel>? posted, SurveyResponse response)
    {
        posted ??= new List<FillQuestionViewModel>();
        var isValid = true;

        foreach (var question in vm.Questions)
        {
            var answer = posted.FirstOrDefault(p => p.Id == question.Id) ?? new FillQuestionViewModel();
            var optionIds = question.Options.Select(o => o.Id).ToList();

            switch (question.Type)
            {
                case QuestionType.SingleChoice:
                    if (answer.SelectedOptionId.HasValue && optionIds.Contains(answer.SelectedOptionId.Value))
                    {
                        question.SelectedOptionId = answer.SelectedOptionId;
                        response.Answers.Add(new Answer { QuestionId = question.Id, QuestionOptionId = answer.SelectedOptionId });
                    }
                    break;

                case QuestionType.MultipleChoice:
                    question.SelectedOptionIds = answer.SelectedOptionIds.Where(optionIds.Contains).Distinct().ToList();
                    foreach (var optionId in question.SelectedOptionIds)
                        response.Answers.Add(new Answer { QuestionId = question.Id, QuestionOptionId = optionId });
                    break;

                case QuestionType.Text:
                    question.TextAnswer = answer.TextAnswer?.Trim();
                    if (question.TextAnswer?.Length > 2000)
                        question.TextAnswer = question.TextAnswer[..2000];
                    if (!string.IsNullOrEmpty(question.TextAnswer))
                        response.Answers.Add(new Answer { QuestionId = question.Id, TextValue = question.TextAnswer });
                    break;
            }

            var isAnswered = response.Answers.Any(a => a.QuestionId == question.Id);
            if (question.IsRequired && !isAnswered)
            {
                question.Error = "Bu soru zorunludur.";
                isValid = false;
            }
        }

        return isValid;
    }

    private static SurveyFillViewModel ToFillViewModel(Survey survey) => new()
    {
        SurveyId = survey.Id,
        Title = survey.Title,
        Description = survey.Description,
        CategoryName = survey.Category.Name,
        OwnerName = survey.User.FullName,
        EndDate = survey.EndDate,
        Questions = survey.Questions.OrderBy(q => q.OrderNo).Select(q => new FillQuestionViewModel
        {
            Id = q.Id,
            OrderNo = q.OrderNo,
            Text = q.Text,
            Type = q.Type,
            IsRequired = q.IsRequired,
            Options = q.Options.OrderBy(o => o.OrderNo)
                               .Select(o => new FillOptionViewModel { Id = o.Id, Text = o.Text })
                               .ToList()
        }).ToList()
    };

    // Anket yanıt kabul etmiyorsa nedenini döner, ediyorsa null
    private async Task<string?> GetClosedReasonAsync(Survey survey)
    {
        if (!survey.IsActive)
            return "Bu anket şu anda yayında değil.";

        if (survey.EndDate.HasValue && survey.EndDate.Value.Date < DateTime.Today)
            return "Bu anketin süresi doldu.";

        if (!survey.Questions.Any())
            return "Bu ankete henüz soru eklenmemiş.";

        if (await _responseRepository.HasRespondedAsync(survey.Id, User.GetUserIdOrNull(), IpAddress))
            return "Bu anketi daha önce yanıtladınız. Katılımınız için teşekkürler!";

        return null;
    }
}
