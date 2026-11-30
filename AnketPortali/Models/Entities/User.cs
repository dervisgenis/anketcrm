using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models.Entities;

public class User : BaseEntity
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Role { get; set; } = UserRoles.User;

    public bool IsActive { get; set; } = true;

    public DateTime? LastLoginAt { get; set; }

    public ICollection<Survey> Surveys { get; set; } = new List<Survey>();
    public ICollection<SurveyResponse> Responses { get; set; } = new List<SurveyResponse>();
}

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}
