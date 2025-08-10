using EnglishTextAnalyzer.Models;
using System;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

public interface ITextProcessingService
{
    Task<TextProcessingResult> ProcessTextFileAsync(string filePath, IProgress<int>? progress = null);
    Task<TextProcessingResult> ProcessTextAsync(string text, IProgress<int>? progress = null);
}
