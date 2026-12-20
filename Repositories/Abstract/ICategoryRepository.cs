using Internet_1.Models.Entities;
using Internet_1.ViewModels;

namespace Internet_1.Repositories.Abstract;

/// <summary>Categories tablosunun repository sözleşmesi.</summary>
public interface ICategoryRepository : IRepository<Category>
{
    /// <summary>Admin listesi: her kategori ve içindeki anket sayısı.</summary>
    Task<List<CategoryViewModel>> GetListAsync();

    Task<Category?> GetWithSurveysAsync(int id);

    Task<bool> NameExistsAsync(string name, int excludeId = 0);

    /// <summary>Anket formundaki açılır liste için kategoriler.</summary>
    Task<List<Category>> GetForSelectAsync(bool onlyActive, int? selectedId);

    /// <summary>Gösterge paneli grafiği: kategori adı ve anket sayısı.</summary>
    Task<List<(string Name, int Count)>> GetSurveyCountsAsync();
}
