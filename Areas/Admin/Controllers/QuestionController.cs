using Internet_1.Helpers;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Areas.Admin.Controllers;

/// <summary>
/// Soru ve seçenek işlemleri. Tüm aksiyonlar AJAX ile çağrılır;
/// liste kısmi görünüm (partial view) olarak döner, diğerleri JSON döner.
/// </summary>
public class QuestionController : AdminBaseController
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IQuestionOptionRepository _optionRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly ISurveyRepository _surveyRepository;

    public QuestionController(IQuestionRepository questionRepository,
                              IQuestionOptionRepository optionRepository,
                              IAnswerRepository answerRepository,
                              ISurveyRepository surveyRepository)
    {
        _questionRepository = questionRepository;
        _optionRepository = optionRepository;
        _answerRepository = answerRepository;
        _surveyRepository = surveyRepository;
    }

    // [AJAX] GET: /Admin/Question/List?surveyId=5
    // Çağıran: Views/Survey/Questions.cshtml → $.ajax  |  Cevap: partial view (HTML)
    [HttpGet]
    public async Task<IActionResult> List(int surveyId)
    {
        var questions = await _questionRepository.GetBySurveyAsync(surveyId);
        return PartialView("_QuestionList", questions);
    }

    // [AJAX] POST: /Admin/Question/Add
    // Çağıran: Views/Survey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(QuestionCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return JsonError(FirstModelError());

        if (!await _surveyRepository.AnyAsync(s => s.Id == model.SurveyId))
            return JsonError("Anket bulunamadı.");

        if (model.Type != QuestionType.Text && model.GetOptions().Count < 2)
            return JsonError("Seçmeli sorular için en az 2 seçenek giriniz (her satıra bir seçenek).");

        var orderNo = await _questionRepository.GetNextOrderAsync(model.SurveyId);
        var question = model.ToQuestion(orderNo);

        await _questionRepository.AddAsync(question);
        await _questionRepository.SaveAsync();
        return JsonSuccess("Soru eklendi.");
    }

    // [AJAX] POST: /Admin/Question/Delete
    // Çağıran: Views/Survey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return JsonError("Soru bulunamadı.");

        var surveyId = question.SurveyId;
        var answerCount = await _answerRepository.CountByQuestionAsync(id);

        await _questionRepository.DeleteWithAnswersAsync(id);
        await _questionRepository.ReorderAsync(surveyId);

        return JsonSuccess(answerCount > 0 ? $"Soru ve {answerCount} cevap silindi." : "Soru silindi.");
    }

    // [AJAX] POST: /Admin/Question/ToggleRequired
    // Çağıran: Views/Survey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRequired(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return JsonError("Soru bulunamadı.");

        question.IsRequired = !question.IsRequired;
        _questionRepository.Update(question);
        await _questionRepository.SaveAsync();
        return JsonSuccess(question.IsRequired ? "Soru zorunlu yapıldı." : "Soru isteğe bağlı yapıldı.");
    }

    // [AJAX] POST: /Admin/Question/AddOption
    // Çağıran: Views/Survey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddOption(OptionCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return JsonError(FirstModelError());

        var question = await _questionRepository.GetByIdAsync(model.QuestionId);
        if (question == null) return JsonError("Soru bulunamadı.");
        if (question.Type == QuestionType.Text)
            return JsonError("Açık uçlu sorulara seçenek eklenemez.");

        await _optionRepository.AddAsync(new QuestionOption
        {
            QuestionId = question.Id,
            Text = model.Text.Trim(),
            OrderNo = await _optionRepository.GetNextOrderAsync(question.Id)
        });
        await _optionRepository.SaveAsync();
        return JsonSuccess("Seçenek eklendi.");
    }

    // [AJAX] POST: /Admin/Question/DeleteOption
    // Çağıran: Views/Survey/Questions.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOption(int id)
    {
        var option = await _optionRepository.GetByIdAsync(id);
        if (option == null) return JsonError("Seçenek bulunamadı.");

        if (await _optionRepository.CountByQuestionAsync(option.QuestionId) <= 2)
            return JsonError("Seçmeli bir soruda en az 2 seçenek bulunmalıdır.");

        var answerCount = await _answerRepository.CountByOptionAsync(id);
        await _optionRepository.DeleteWithAnswersAsync(id);

        return JsonSuccess(answerCount > 0 ? $"Seçenek ve {answerCount} cevap silindi." : "Seçenek silindi.");
    }
}
