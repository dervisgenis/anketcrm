using Internet_1.Data;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Repositories.Concrete;

/// <summary>Answers tablosunun repository'si.</summary>
public class AnswerRepository : Repository<Answer>, IAnswerRepository
{
    public AnswerRepository(AppDbContext context) : base(context) { }

    public async Task<int> CountByQuestionAsync(int questionId) =>
        await _dbSet.CountAsync(a => a.QuestionId == questionId);

    public async Task<int> CountByOptionAsync(int optionId) =>
        await _dbSet.CountAsync(a => a.QuestionOptionId == optionId);
}
