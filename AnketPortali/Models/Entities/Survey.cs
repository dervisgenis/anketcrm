using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models.Entities;

public class Survey : BaseEntity
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    /// <summary>Anketi oluşturan kullanıcı.</summary>
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    /// <summary>Üye olmayan ziyaretçiler de yanıtlayabilir mi?</summary>
    public bool AllowAnonymous { get; set; } = true;

    public DateTime? EndDate { get; set; }

    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<SurveyResponse> Responses { get; set; } = new List<SurveyResponse>();
}
