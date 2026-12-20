using Internet_1.Data;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Repositories.Concrete;

/// <summary>Surveys tablosunun repository'si.</summary>
public class SurveyRepository : Repository<Survey>, ISurveyRepository
{
    public SurveyRepository(AppDbContext context) : base(context) { }

    public async Task<List<SurveyListItemViewModel>> GetListAsync(string? search = null, int? categoryId = null,
                                                                  bool? isActive = null, int? take = null,
                                                                  int? userId = null, bool onlyOpen = false)
    {
        var query = _dbSet.AsNoTracking();

        if (userId.HasValue)
            query = query.Where(s => s.UserId == userId.Value);

        if (onlyOpen)
        {
            var today = DateTime.Today;
            query = query.Where(s => s.IsActive && (s.EndDate == null || s.EndDate >= today));
        }

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.Title.Contains(search) || (s.Description != null && s.Description.Contains(search)));

        if (categoryId.HasValue && categoryId > 0)
            query = query.Where(s => s.CategoryId == categoryId);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        var projected = query
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new SurveyListItemViewModel
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                CategoryName = s.Category.Name,
                OwnerName = s.User.FullName,
                QuestionCount = s.Questions.Count,
                ResponseCount = s.Responses.Count,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                EndDate = s.EndDate
            });

        if (take.HasValue)
            projected = projected.Take(take.Value);

        return await projected.ToListAsync();
    }

    public async Task<Survey?> GetWithCategoryAsync(int id) =>
        await _dbSet.Include(s => s.Category)
                    .Include(s => s.Responses)
                    .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Survey?> GetWithResultsAsync(int id) =>
        await _dbSet.AsNoTracking()
                    .Include(s => s.Category)
                    .Include(s => s.User)
                    .Include(s => s.Questions).ThenInclude(q => q.Options).ThenInclude(o => o.Answers)
                    .Include(s => s.Questions).ThenInclude(q => q.Answers)
                    .Include(s => s.Responses).ThenInclude(r => r.User)
                    .Include(s => s.Responses).ThenInclude(r => r.Answers)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Survey?> GetForFillAsync(int id) =>
        await _dbSet.AsNoTracking()
                    .Include(s => s.Category)
                    .Include(s => s.User)
                    .Include(s => s.Questions.OrderBy(q => q.OrderNo))
                        .ThenInclude(q => q.Options.OrderBy(o => o.OrderNo))
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(s => s.Id == id);

    /// <summary>
    /// Anketi tüm alt kayıtlarıyla siler. Önce cevaplar, sonra yanıtlar,
    /// en son anket silinir (sorular ve seçenekler cascade ile gider).
    /// </summary>
    public async Task DeleteWithDetailsAsync(int id)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        await _context.Answers.Where(a => a.SurveyResponse.SurveyId == id).ExecuteDeleteAsync();
        await _context.SurveyResponses.Where(r => r.SurveyId == id).ExecuteDeleteAsync();
        await _dbSet.Where(s => s.Id == id).ExecuteDeleteAsync();

        await tx.CommitAsync();
    }
}
