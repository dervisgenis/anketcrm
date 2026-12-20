using Internet_1.Models.Entities;

namespace Internet_1.Repositories.Abstract;

/// <summary>QuestionOptions tablosunun repository sözleşmesi.</summary>
public interface IQuestionOptionRepository : IRepository<QuestionOption>
{
    Task<int> GetNextOrderAsync(int questionId);
    Task<int> CountByQuestionAsync(int questionId);
    Task DeleteWithAnswersAsync(int optionId);

    /// <summary>Bu kaydın bağlı olduğu anketin sahibinin Id'si (yetki kontrolü için).</summary>
    Task<int?> GetOwnerIdAsync(int optionId);
}
