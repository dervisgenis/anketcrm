using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Internet_1.Models.Entities;

/// <summary>
/// ASP.NET Identity kullanıcısı. Id, Email, UserName, PasswordHash gibi alanlar
/// IdentityUser sınıfından gelir; burada sadece projeye özel alanlar eklenir.
/// Tablo adı: AspNetUsers
/// </summary>
public class User : IdentityUser<int>
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? LastLoginAt { get; set; }

    public ICollection<Survey> Surveys { get; set; } = new List<Survey>();
    public ICollection<SurveyResponse> Responses { get; set; } = new List<SurveyResponse>();
}
