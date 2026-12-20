using Internet_1.Models.Entities;
using Internet_1.ViewModels;

namespace Internet_1.Repositories.Abstract;

/// <summary>Surveys tablosunun repository sözleşmesi.</summary>
public interface ISurveyRepository : IRepository<Survey>
{
    /// <summary>
    /// Anket listesi. userId verilirse sadece o kullanıcının anketleri,
    /// onlyOpen = true ise yayında ve süresi dolmamış anketler gelir.
    /// </summary>
    Task<List<SurveyListItemViewModel>> GetListAsync(string? search = null, int? categoryId = null,
                                                     bool? isActive = null, int? take = null,
                                                     int? userId = null, bool onlyOpen = false);
    Task<Survey?> GetWithCategoryAsync(int id);
    Task<Survey?> GetWithResultsAsync(int id);

    /// <summary>Anket doldurma sayfası için: sorular ve seçenekler sıralı.</summary>
    Task<Survey?> GetForFillAsync(int id);

    Task DeleteWithDetailsAsync(int id);
}
