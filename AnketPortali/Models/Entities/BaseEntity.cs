namespace AnketPortali.Models.Entities;

/// <summary>
/// Tüm tabloların ortak alanları.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
