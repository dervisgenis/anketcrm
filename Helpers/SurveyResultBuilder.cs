using Internet_1.Models.Entities;
using Internet_1.ViewModels;

namespace Internet_1.Helpers;

/// <summary>
/// Bir anketin sorularını ve yanıtlarını rapor modeline dönüştürür.
/// Hem yönetim panelindeki hem de "Anketlerim"deki sonuç sayfası bunu kullanır.
/// </summary>
public static class SurveyResultBuilder
{
    public static SurveyResultViewModel Build(Survey survey)
    {
        return new SurveyResultViewModel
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
                // Bu soruyu yanıtlayan kişi sayısı (çoklu seçimde bir kişi birden fazla satır yazar)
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
    }
}
