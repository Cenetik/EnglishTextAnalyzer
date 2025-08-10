using System;
using System.Collections.Generic;

namespace EnglishTextAnalyzer.Models;

/// <summary>
/// Результат обработки текста
/// </summary>
public class TextProcessingResult
{
    public Dictionary<string, int> WordFrequencies { get; set; } = new();
    public Dictionary<string, List<string>> WordForms { get; set; } = new();
    public int TotalWords { get; set; }
    public int UniqueWords { get; set; }
    public TimeSpan ProcessingTime { get; set; }
}