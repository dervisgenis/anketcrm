using Internet_1.Data;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Repositories.Concrete;

/// <summary>QuestionOptions tablosunun repository'si.</summary>
public class QuestionOptionRepository : Repository<QuestionOption>, IQuestionOptionRepository
{
    public QuestionOptionRepository(AppDbContext context) : base(context) { }

    public async Task<int> GetNextOrderAsync(int questionId) =>
        (await _dbSet.Where(o => o.QuestionId == questionId).MaxAsync(o => (int?)o.OrderNo) ?? 0) + 1;

    public async Task<int> CountByQuestionAsync(int questionId) =>
        await _dbSet.CountAsync(o => o.QuestionId == questionId);

    /// <summary>Seçeneği, bu seçeneğin işaretlendiği cevaplarla birlikte siler.</summary>
    public async Task DeleteWithAnswersAsync(int optionId)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        await _context.Answers.Where(a => a.QuestionOptionId == optionId).ExecuteDeleteAsync();
        await _dbSet.Where(o => o.Id == optionId).ExecuteDeleteAsync();
        await tx.CommitAsync();
    }

    public async Task<int?> GetOwnerIdAsync(int optionId) =>
        await _dbSet.Where(o => o.Id == optionId).Select(o => (int?)o.Question.Survey.UserId).FirstOrDefaultAsync();
}
