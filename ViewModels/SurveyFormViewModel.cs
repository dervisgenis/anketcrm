using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Internet_1.ViewModels;

/// <summary>Anket oluşturma / düzenleme formu.</summary>
public class SurveyFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Anket başlığı zorunludur.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Başlık 3-200 karakter olmalıdır.")]
    [Display(Name = "Anket Başlığı")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Kategori seçiniz.")]
    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    [Display(Name = "Yayında")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Üye olmayanlar da yanıtlayabilir")]
    public bool AllowAnonymous { get; set; } = true;

    [DataType(DataType.Date)]
    [Display(Name = "Bitiş Tarihi")]
    public DateTime? EndDate { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

    // Yeni ankette bitiş tarihi geçmişte olamaz
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Id == 0 && EndDate.HasValue && EndDate.Value.Date < DateTime.Today)
            yield return new ValidationResult("Bitiş tarihi bugünden önce olamaz.", new[] { nameof(EndDate) });
    }
}
