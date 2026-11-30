using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models.Entities;

/// <summary>
/// Bir kişinin bir anketi bir kez doldurması (yanıt oturumu).
/// </summary>
public class SurveyResponse : BaseEntity
{
    public int SurveyId { get; set; }
    public Survey Survey { get; set; } = null!;

    /// <summary>Üye değilse null (anonim yanıt).</summary>
    public int? UserId { get; set; }
    public User? User { get; set; }

    [MaxLength(50)]
    public string? IpAddress { get; set; }

    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
