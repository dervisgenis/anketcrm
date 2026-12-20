using Internet_1.Models.Entities;

namespace Internet_1.Repositories.Abstract;

/// <summary>Questions tablosunun repository sözleşmesi.</summary>
public interface IQuestionRepository : IRepository<Question>
{
    Task<List<Question>> GetBySurveyAsync(int surveyId);
    Task<int> GetNextOrderAsync(int surveyId);
    Task DeleteWithAnswersAsync(int questionId);
    Task ReorderAsync(int surveyId);

    /// <summary>Bu kaydın bağlı olduğu anketin sahibinin Id'si (yetki kontrolü için).</summary>
    Task<int?> GetOwnerIdAsync(int questionId);
}
