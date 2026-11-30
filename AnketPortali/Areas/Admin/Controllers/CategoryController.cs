using AnketPortali.Models.Entities;
using AnketPortali.Repositories;
using AnketPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Areas.Admin.Controllers;

/// <summary>
/// Kategori yönetimi. Listeleme, ekleme, düzenleme ve silme
/// işlemlerinin tamamı AJAX (JSON) ile yapılır.
/// </summary>
public class CategoryController : AdminBaseController
{
    private readonly IRepository<Category> _categoryRepository;

    public CategoryController(IRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public IActionResult Index() => View();

    // GET: /Admin/Category/GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _categoryRepository.Query()
            .AsNoTracking()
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

        var result = list.Select(c => new CategoryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            IsActive = c.IsActive,
            SurveyCount = c.SurveyCount,
            CreatedAt = c.CreatedAt.ToString("dd.MM.yyyy")
        });

        return Json(result);
    }

    // GET: /Admin/Category/Get/5
    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var c = await _categoryRepository.GetByIdAsync(id);
        if (c == null) return JsonError("Kategori bulunamadı.");

        return JsonSuccess("", new CategoryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            IsActive = c.IsActive
        });
    }

    // POST: /Admin/Category/Save   (Id = 0 ise ekleme, değilse güncelleme)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CategoryViewModel model)
    {
        if (!ModelState.IsValid)
            return JsonError(FirstModelError());

        var name = model.Name.Trim();
        if (await _categoryRepository.AnyAsync(c => c.Name == name && c.Id != model.Id))
            return JsonError("Bu isimde bir kategori zaten mevcut.");

        if (model.Id == 0)
        {
            await _categoryRepository.AddAsync(new Category
            {
                Name = name,
                Description = model.Description?.Trim(),
                IsActive = model.IsActive
            });
            await _categoryRepository.SaveAsync();
            return JsonSuccess("Kategori eklendi.");
        }

        var category = await _categoryRepository.GetByIdAsync(model.Id);
        if (category == null) return JsonError("Kategori bulunamadı.");

        category.Name = name;
        category.Description = model.Description?.Trim();
        category.IsActive = model.IsActive;
        _categoryRepository.Update(category);
        await _categoryRepository.SaveAsync();
        return JsonSuccess("Kategori güncellendi.");
    }

    // POST: /Admin/Category/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryRepository.FirstOrDefaultAsync(c => c.Id == id, c => c.Surveys);
        if (category == null) return JsonError("Kategori bulunamadı.");

        if (category.Surveys.Any())
            return JsonError($"Bu kategoride {category.Surveys.Count} anket var. Önce anketleri başka kategoriye taşıyın veya silin.");

        _categoryRepository.Delete(category);
        await _categoryRepository.SaveAsync();
        return JsonSuccess("Kategori silindi.");
    }
}
