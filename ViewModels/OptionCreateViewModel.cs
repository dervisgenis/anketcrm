using System.ComponentModel.DataAnnotations;

namespace Internet_1.ViewModels;

/// <summary>AJAX ile seçenek ekleme.</summary>
public class OptionCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int QuestionId { get; set; }

    [Required(ErrorMessage = "Seçenek metni zorunludur.")]
    [StringLength(250)]
    public string Text { get; set; } = string.Empty;
}
