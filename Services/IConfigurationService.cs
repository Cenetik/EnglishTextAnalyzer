using EnglishTextAnalyzer.Models;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

public interface IConfigurationService
{
    Task<TranslatorsConfig> GetTranslatorsConfigAsync();
    Task<string> GetSettingAsync(string key, string defaultValue = "");
    Task SetSettingAsync(string key, string value);
    Task<TranslatorConfig> GetDefaultTranslatorAsync();
}