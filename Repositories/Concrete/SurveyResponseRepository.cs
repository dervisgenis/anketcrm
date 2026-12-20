using Internet_1.Data;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Repositories.Concrete;

/// <summary>SurveyResponses tablosunun repository'si.</summary>
public class SurveyResponseRepository : Repository<SurveyResponse>, ISurveyResponseRepository
{
    public SurveyResponseRepository(AppDbContext context) : base(context) { }

    public async Task<List<RecentResponseViewModel>> GetRecentAsync(int count) =>
        await _dbSet.AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .Select(r => new RecentResponseViewModel
            {
                SurveyTitle = r.Survey.Title,
                UserName = r.User != null ? r.User.FullName : "Anonim katılımcı",
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

    public async Task<Dictionary<DateTime, int>> GetDailyCountsAsync(DateTime since)
    {
        var daily = await _dbSet.AsNoTracking()
            .Where(r => r.CreatedAt >= since)
            .GroupBy(r => r.CreatedAt.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToListAsync();

        return daily.ToDictionary(x => x.Day, x => x.Count);
    }

    public async Task<bool> HasRespondedAsync(int surveyId, int? userId, string? ipAddress)
    {
        if (userId.HasValue)
            return await _dbSet.AnyAsync(r => r.SurveyId == surveyId && r.UserId == userId.Value);

        return !string.IsNullOrEmpty(ipAddress) &&
               await _dbSet.AnyAsync(r => r.SurveyId == surveyId && r.UserId == null && r.IpAddress == ipAddress);
    }
}
