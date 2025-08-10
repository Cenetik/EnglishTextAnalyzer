using System.Collections.Generic;

namespace EnglishTextAnalyzer.Models;

/// <summary>
/// Конфигурация переводчика
/// </summary>
public class TranslatorConfig
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

/// <summary>
/// Корневая модель для конфигурации переводчиков
/// </summary>
public class TranslatorsConfig
{
    public List<TranslatorConfig> Translators { get; set; } = new();
}