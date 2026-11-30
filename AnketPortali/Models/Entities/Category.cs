using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models.Entities;

public class Category : BaseEntity
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Survey> Surveys { get; set; } = new List<Survey>();
}
