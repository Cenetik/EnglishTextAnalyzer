using System;
using System.ComponentModel.DataAnnotations;

namespace EnglishTextAnalyzer.Models;

/// <summary>
/// Модель записи слова в словаре
/// </summary>
public class WordEntry
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Word { get; set; } = string.Empty;

    /// <summary>
    /// Частота употребления слова в тексте
    /// </summary>
    public int Frequency { get; set; }

    /// <summary>
    /// Перевод слова (может быть пустым)
    /// </summary>
    [MaxLength(500)]
    public string? Translation { get; set; }

    /// <summary>
    /// Дата первого добавления слова
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата последнего обновления
    /// </summary>
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Все варианты форм слова, найденные в тексте
    /// </summary>
    [MaxLength(1000)]
    public string WordForms { get; set; } = string.Empty;
}