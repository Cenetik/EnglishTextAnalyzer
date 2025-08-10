using System;
using System.ComponentModel.DataAnnotations;

namespace EnglishTextAnalyzer.Models;

/// <summary>
/// Модель настроек приложения
/// </summary>
public class AppSettings
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Key { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Value { get; set; } = string.Empty;

    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
}