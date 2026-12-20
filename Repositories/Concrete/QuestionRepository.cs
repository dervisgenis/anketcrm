using Internet_1.Data;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Repositories.Concrete;

/// <summary>Questions tablosunun repository'si.</summary>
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

    /// <summary>Soruyu, verilen cevaplarla birlikte siler (seçenekler cascade ile gider).</summary>
    public async Task DeleteWithAnswersAsync(int questionId)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        await _context.Answers.Where(a => a.QuestionId == questionId).ExecuteDeleteAsync();
        await _dbSet.Where(q => q.Id == questionId).ExecuteDeleteAsync();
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

    public async Task<int?> GetOwnerIdAsync(int questionId) =>
        await _dbSet.Where(q => q.Id == questionId).Select(q => (int?)q.Survey.UserId).FirstOrDefaultAsync();
}
