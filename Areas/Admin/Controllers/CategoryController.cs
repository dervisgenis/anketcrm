using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Areas.Admin.Controllers;

/// <summary>
/// Kategori yönetimi. Listeleme, ekleme, düzenleme ve silme
/// işlemlerinin tamamı AJAX (JSON) ile yapılır.
/// </summary>
public class CategoryController : AdminBaseController
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public IActionResult Index() => View();

    // [AJAX] GET: /Admin/Category/GetAll
    // Çağıran: Views/Category/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Json(await _categoryRepository.GetListAsync());

    // [AJAX] GET: /Admin/Category/Get/5
    // Çağıran: Views/Category/Index.cshtml → $.ajax  |  Cevap: JSON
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

    // [AJAX] POST: /Admin/Category/Save   (Id = 0 ise ekleme, değilse güncelleme)
    // Çağıran: Views/Category/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CategoryViewModel model)
    {
        if (!ModelState.IsValid)
            return JsonError(FirstModelError());

        var name = model.Name.Trim();
        if (await _categoryRepository.NameExistsAsync(name, model.Id))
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

    // [AJAX] POST: /Admin/Category/Delete
    // Çağıran: Views/Category/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryRepository.GetWithSurveysAsync(id);
        if (category == null) return JsonError("Kategori bulunamadı.");

        if (category.Surveys.Any())
            return JsonError($"Bu kategoride {category.Surveys.Count} anket var. Önce anketleri başka kategoriye taşıyın veya silin.");

        _categoryRepository.Delete(category);
        await _categoryRepository.SaveAsync();
        return JsonSuccess("Kategori silindi.");
    }
}
