using Internet_1.Models.Entities;
using Internet_1.ViewModels;

namespace Internet_1.Repositories.Abstract;

/// <summary>SurveyResponses tablosunun repository sözleşmesi.</summary>
public interface ISurveyResponseRepository : IRepository<SurveyResponse>
{
    /// <summary>Gösterge panelindeki "Son Yanıtlar" listesi.</summary>
    Task<List<RecentResponseViewModel>> GetRecentAsync(int count);

    /// <summary>Verilen tarihten bugüne her günün yanıt sayısı.</summary>
    Task<Dictionary<DateTime, int>> GetDailyCountsAsync(DateTime since);

    /// <summary>
    /// Bu kişi anketi daha önce yanıtlamış mı? Üyeler kullanıcı Id'sine,
    /// anonim katılımcılar IP adresine göre kontrol edilir.
    /// </summary>
    Task<bool> HasRespondedAsync(int surveyId, int? userId, string? ipAddress);
}
