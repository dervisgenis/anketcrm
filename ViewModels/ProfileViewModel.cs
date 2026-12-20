using System.ComponentModel.DataAnnotations;

namespace Internet_1.ViewModels;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad soyad 3-100 karakter olmalıdır.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    // Aşağıdakiler yalnızca gösterim içindir (formdan gelmez)
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public int SurveyCount { get; set; }
    public int ResponseCount { get; set; }
}
