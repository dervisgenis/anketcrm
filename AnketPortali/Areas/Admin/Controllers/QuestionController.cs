using AnketPortali.Models.Entities;
using AnketPortali.Repositories;
using AnketPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Areas.Admin.Controllers;

/// <summary>
/// Soru ve seçenek işlemleri. Tüm aksiyonlar AJAX ile çağrılır;
/// liste kısmi görünüm (partial view) olarak döner, diğerleri JSON döner.
/// </summary>
public class QuestionController : AdminBaseController
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ISurveyRepository _surveyRepository;

    public QuestionController(IQuestionRepository questionRepository, ISurveyRepository surveyRepository)
    {
        _questionRepository = questionRepository;
        _surveyRepository = surveyRepository;
    }

    // GET: /Admin/Question/List?surveyId=5
    [HttpGet]
    public async Task<IActionResult> List(int surveyId)
    {
        var questions = await _questionRepository.GetBySurveyAsync(surveyId);
        return PartialView("_QuestionList", questions);
    }

    // POST: /Admin/Question/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(QuestionCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return JsonError(FirstModelError());

        if (!await _surveyRepository.AnyAsync(s => s.Id == model.SurveyId))
            return JsonError("Anket bulunamadı.");

        var options = (model.OptionsText ?? string.Empty)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct()
            .ToList();

        if (model.Type != QuestionType.Text && options.Count < 2)
            return JsonError("Seçmeli sorular için en az 2 seçenek giriniz (her satıra bir seçenek).");

        var question = new Question
        {
            SurveyId = model.SurveyId,
            Text = model.Text.Trim(),
            Type = model.Type,
            IsRequired = model.IsRequired,
            OrderNo = await _questionRepository.GetNextOrderAsync(model.SurveyId)
        };

        if (model.Type != QuestionType.Text)
        {
            for (int i = 0; i < options.Count; i++)
                question.Options.Add(new QuestionOption { Text = options[i], OrderNo = i + 1 });
        }

        await _questionRepository.AddAsync(question);
        await _questionRepository.SaveAsync();
        return JsonSuccess("Soru eklendi.");
    }

    // POST: /Admin/Question/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return JsonError("Soru bulunamadı.");

        var surveyId = question.SurveyId;
        await _questionRepository.DeleteWithAnswersAsync(id);
        await _questionRepository.ReorderAsync(surveyId);
        return JsonSuccess("Soru silindi.");
    }

    // POST: /Admin/Question/ToggleRequired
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

    // POST: /Admin/Question/AddOption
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

        await _questionRepository.AddOptionAsync(new QuestionOption
        {
            QuestionId = question.Id,
            Text = model.Text.Trim(),
            OrderNo = await _questionRepository.GetNextOptionOrderAsync(question.Id)
        });
        await _questionRepository.SaveAsync();
        return JsonSuccess("Seçenek eklendi.");
    }

    // POST: /Admin/Question/DeleteOption
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOption(int id)
    {
        var option = await _questionRepository.GetOptionAsync(id);
        if (option == null) return JsonError("Seçenek bulunamadı.");

        var optionCount = await _questionRepository.Query()
            .Where(q => q.Id == option.QuestionId)
            .Select(q => q.Options.Count)
            .FirstOrDefaultAsync();

        if (optionCount <= 2)
            return JsonError("Seçmeli bir soruda en az 2 seçenek bulunmalıdır.");

        await _questionRepository.DeleteOptionAsync(id);
        return JsonSuccess("Seçenek silindi.");
    }
}
