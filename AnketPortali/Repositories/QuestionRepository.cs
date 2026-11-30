using AnketPortali.Data;
using AnketPortali.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Repositories;

public interface IQuestionRepository : IRepository<Question>
{
    Task<List<Question>> GetBySurveyAsync(int surveyId);
    Task<int> GetNextOrderAsync(int surveyId);
    Task<int> GetNextOptionOrderAsync(int questionId);
    Task<QuestionOption?> GetOptionAsync(int optionId);
    Task AddOptionAsync(QuestionOption option);
    Task DeleteWithAnswersAsync(int questionId);
    Task DeleteOptionAsync(int optionId);
    Task ReorderAsync(int surveyId);
}

public class QuestionRepository : Repository<Question>, IQuestionRepository
{
    public QuestionRepository(AppDbContext context) : base(context) { }

    public async Task<List<Question>> GetBySurveyAsync(int surveyId) =>
        await _dbSet.AsNoTracking()
                    .Where(q => q.SurveyId == surveyId)
                    .Include(q => q.Options.OrderBy(o => o.OrderNo))
                    .Include(q => q.Answers)
                    .OrderBy(q => q.OrderNo)
                    .AsSplitQuery()
                    .ToListAsync();

    public async Task<int> GetNextOrderAsync(int surveyId) =>
        (await _dbSet.Where(q => q.SurveyId == surveyId).MaxAsync(q => (int?)q.OrderNo) ?? 0) + 1;

    public async Task<int> GetNextOptionOrderAsync(int questionId) =>
        (await _context.QuestionOptions.Where(o => o.QuestionId == questionId).MaxAsync(o => (int?)o.OrderNo) ?? 0) + 1;

    public async Task<QuestionOption?> GetOptionAsync(int optionId) =>
        await _context.QuestionOptions.Include(o => o.Question).FirstOrDefaultAsync(o => o.Id == optionId);

    public async Task AddOptionAsync(QuestionOption option) =>
        await _context.QuestionOptions.AddAsync(option);

    public async Task DeleteWithAnswersAsync(int questionId)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        await _context.Answers.Where(a => a.QuestionId == questionId).ExecuteDeleteAsync();
        await _dbSet.Where(q => q.Id == questionId).ExecuteDeleteAsync();   // seçenekler cascade
        await tx.CommitAsync();
    }

    public async Task DeleteOptionAsync(int optionId)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        await _context.Answers.Where(a => a.QuestionOptionId == optionId).ExecuteDeleteAsync();
        await _context.QuestionOptions.Where(o => o.Id == optionId).ExecuteDeleteAsync();
        await tx.CommitAsync();
    }

    /// <summary>Silme sonrası soru numaralarını 1'den itibaren yeniden dizer.</summary>
    public async Task ReorderAsync(int surveyId)
    {
        var questions = await _dbSet.Where(q => q.SurveyId == surveyId).OrderBy(q => q.OrderNo).ToListAsync();
        for (int i = 0; i < questions.Count; i++)
            questions[i].OrderNo = i + 1;
        await _context.SaveChangesAsync();
    }
}
