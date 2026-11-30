using AnketPortali.Data;
using AnketPortali.Models.Entities;
using AnketPortali.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<List<UserListItemViewModel>> GetListAsync(string? search, string? role);
    Task DeleteWithDetailsAsync(int id);
}

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == normalized);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await _dbSet.AnyAsync(u => u.Email == normalized && (excludeId == null || u.Id != excludeId));
    }

    public async Task<List<UserListItemViewModel>> GetListAsync(string? search, string? role)
    {
        var query = _dbSet.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search));

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.Role == role);

        return await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                SurveyCount = u.Surveys.Count,
                ResponseCount = u.Responses.Count,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();
    }

    /// <summary>
    /// Kullanıcıyı, oluşturduğu anketler ve bu anketlere verilen yanıtlarla birlikte siler.
    /// Kullanıcının başka anketlere verdiği yanıtlar anonim olarak kalır (SetNull).
    /// </summary>
    public async Task DeleteWithDetailsAsync(int id)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        await _context.Answers.Where(a => a.SurveyResponse.Survey.UserId == id).ExecuteDeleteAsync();
        await _context.SurveyResponses.Where(r => r.Survey.UserId == id).ExecuteDeleteAsync();
        await _context.Surveys.Where(s => s.UserId == id).ExecuteDeleteAsync();
        await _context.Users.Where(u => u.Id == id).ExecuteDeleteAsync();

        await tx.CommitAsync();
    }
}
