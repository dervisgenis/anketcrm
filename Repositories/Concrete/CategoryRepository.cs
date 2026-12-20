using Internet_1.Data;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Repositories.Concrete;

/// <summary>Categories tablosunun repository'si.</summary>
public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<List<CategoryViewModel>> GetListAsync()
    {
        var list = await _dbSet.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Description,
                c.IsActive,
                SurveyCount = c.Surveys.Count,
                c.CreatedAt
            })
            .ToListAsync();

        return list.Select(c => new CategoryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            IsActive = c.IsActive,
            SurveyCount = c.SurveyCount,
            CreatedAt = c.CreatedAt.ToString("dd.MM.yyyy")
        }).ToList();
    }

    public async Task<Category?> GetWithSurveysAsync(int id) =>
        await _dbSet.Include(c => c.Surveys).FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> NameExistsAsync(string name, int excludeId = 0) =>
        await _dbSet.AnyAsync(c => c.Name == name && c.Id != excludeId);

    public async Task<List<Category>> GetForSelectAsync(bool onlyActive, int? selectedId)
    {
        var query = _dbSet.AsNoTracking();
        if (onlyActive)
            query = query.Where(c => c.IsActive || c.Id == selectedId);

        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<List<(string Name, int Count)>> GetSurveyCountsAsync()
    {
        var list = await _dbSet.AsNoTracking()
            .Select(c => new { c.Name, Count = c.Surveys.Count })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        return list.Select(x => (x.Name, x.Count)).ToList();
    }
}
