using EnglishTextAnalyzer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

public interface ITranslatorService
{
    Task<string> GetTranslationUrlAsync(string word, string? translatorName = null);
    Task<IEnumerable<TranslatorConfig>> GetAvailableTranslatorsAsync();
    Task SetDefaultTranslatorAsync(string translatorName);
    Task<TranslatorConfig> GetDefaultTranslatorAsync();
}
