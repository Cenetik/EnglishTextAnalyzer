using EnglishTextAnalyzer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

public interface IExportService
{
    Task<string> ExportToJsonAsync(IEnumerable<WordEntry> words, string? filePath = null);
    Task<string> ExportToCsvAsync(IEnumerable<WordEntry> words, string? filePath = null);
    Task<bool> ValidateExportPathAsync(string filePath);
}
