using System.ComponentModel.DataAnnotations;
using AnketPortali.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AnketPortali.ViewModels;

/// <summary>Anket oluşturma / düzenleme formu.</summary>
public class SurveyFormViewModel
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
}

/// <summary>Anket listelerinde bir satır.</summary>
public class SurveyListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int QuestionCount { get; set; }
    public int ResponseCount { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EndDate { get; set; }
}

/// <summary>Admin anket listesi + filtreler.</summary>
public class SurveyIndexViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Status { get; set; }   // "active" | "passive" | null
    public List<SurveyListItemViewModel> Surveys { get; set; } = new();
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}

/// <summary>Soru yönetim sayfası.</summary>
public class SurveyQuestionsViewModel
{
    public int SurveyId { get; set; }
    public string SurveyTitle { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int ResponseCount { get; set; }
}

/// <summary>AJAX ile soru ekleme.</summary>
public class QuestionCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int SurveyId { get; set; }

    [Required(ErrorMessage = "Soru metni zorunludur.")]
    [StringLength(500, ErrorMessage = "Soru en fazla 500 karakter olabilir.")]
    public string Text { get; set; } = string.Empty;

    public QuestionType Type { get; set; } = QuestionType.SingleChoice;

    public bool IsRequired { get; set; } = true;

    /// <summary>Her satır bir seçenek.</summary>
    public string? OptionsText { get; set; }
}

/// <summary>AJAX ile seçenek ekleme.</summary>
public class OptionCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int QuestionId { get; set; }

    [Required(ErrorMessage = "Seçenek metni zorunludur.")]
    [StringLength(250)]
    public string Text { get; set; } = string.Empty;
}

/// <summary>Anket sonuç raporu.</summary>
public class SurveyResultViewModel
{
    public int SurveyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int TotalResponses { get; set; }
    public int AnonymousResponses { get; set; }
    public DateTime? LastResponseAt { get; set; }
    public List<QuestionResultViewModel> Questions { get; set; } = new();
    public List<ResponseItemViewModel> Responses { get; set; } = new();
}

public class QuestionResultViewModel
{
    public int OrderNo { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int AnsweredCount { get; set; }
    public List<OptionResultViewModel> Options { get; set; } = new();
    public List<string> TextAnswers { get; set; } = new();
}

public class OptionResultViewModel
{
    public string Text { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}

public class ResponseItemViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public int AnswerCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
