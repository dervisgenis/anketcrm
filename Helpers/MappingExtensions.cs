using Internet_1.Models.Entities;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Internet_1.Helpers;

/// <summary>Entity ↔ ViewModel dönüşümleri.</summary>
public static class MappingExtensions
{
    public static SurveyFormViewModel ToFormViewModel(this Survey survey) => new()
    {
        Id = survey.Id,
        Title = survey.Title,
        Description = survey.Description,
        CategoryId = survey.CategoryId,
        IsActive = survey.IsActive,
        AllowAnonymous = survey.AllowAnonymous,
        EndDate = survey.EndDate
    };

    public static SurveyQuestionsViewModel ToQuestionsViewModel(this Survey survey) => new()
    {
        SurveyId = survey.Id,
        SurveyTitle = survey.Title,
        CategoryName = survey.Category.Name,
        IsActive = survey.IsActive,
        ResponseCount = survey.Responses.Count
    };

    public static Survey ToSurvey(this SurveyFormViewModel model, int userId)
    {
        var survey = new Survey { UserId = userId };
        model.ApplyTo(survey);
        return survey;
    }

    public static void ApplyTo(this SurveyFormViewModel model, Survey survey)
    {
        survey.Title = model.Title.Trim();
        survey.Description = model.Description?.Trim();
        survey.CategoryId = model.CategoryId;
        survey.IsActive = model.IsActive;
        survey.AllowAnonymous = model.AllowAnonymous;
        survey.EndDate = model.EndDate;
    }

    public static List<SelectListItem> ToSelectList(this IEnumerable<Category> categories, int? selectedId) =>
        categories.Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == selectedId)).ToList();

    /// <summary>Seçenek kutusundaki metni satırlara böler (boş ve tekrar eden satırlar atılır).</summary>
    public static List<string> GetOptions(this QuestionCreateViewModel model) =>
        (model.OptionsText ?? string.Empty)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct()
            .ToList();

    public static Question ToQuestion(this QuestionCreateViewModel model, int orderNo)
    {
        var question = new Question
        {
            SurveyId = model.SurveyId,
            Text = model.Text.Trim(),
            Type = model.Type,
            IsRequired = model.IsRequired,
            OrderNo = orderNo
        };

        if (model.Type != QuestionType.Text)
        {
            var options = model.GetOptions();
            for (int i = 0; i < options.Count; i++)
                question.Options.Add(new QuestionOption { Text = options[i], OrderNo = i + 1 });
        }

        return question;
    }
}
