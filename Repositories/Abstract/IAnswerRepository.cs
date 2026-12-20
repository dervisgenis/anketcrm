using Internet_1.Models.Entities;

namespace Internet_1.Repositories.Abstract;

/// <summary>Answers tablosunun repository sözleşmesi.</summary>
public interface IAnswerRepository : IRepository<Answer>
{
    Task<int> CountByQuestionAsync(int questionId);
    Task<int> CountByOptionAsync(int optionId);
}
