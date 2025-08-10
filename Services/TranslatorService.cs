using EnglishTextAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace EnglishTextAnalyzer.Services;

/// <summary>
/// Сервис для работы с переводчиками
/// </summary>
public class TranslatorService : ITranslatorService
{
    private readonly IConfigurationService _configurationService;

    public TranslatorService(IConfigurationService configurationService)
    {
        _configurationService = configurationService;
    }

    public async Task<string> GetTranslationUrlAsync(string word, string? translatorName = null)
    {
        if (string.IsNullOrWhiteSpace(word))
            throw new ArgumentException("Слово не может быть пустым", nameof(word));

        var config = await _configurationService.GetTranslatorsConfigAsync();

        TranslatorConfig translator;
        if (!string.IsNullOrWhiteSpace(translatorName))
        {
            translator = config.Translators.FirstOrDefault(t => t.Name == translatorName)
                        ?? await GetDefaultTranslatorAsync();
        }
        else
        {
            translator = await GetDefaultTranslatorAsync();
        }

        // Кодируем слово для URL
        var encodedWord = HttpUtility.UrlEncode(word.Trim().ToLower());

        // Заменяем плейсхолдер {word} на закодированное слово
        var url = translator.Url.Replace("{word}", encodedWord);

        return url;
    }

    public async Task<IEnumerable<TranslatorConfig>> GetAvailableTranslatorsAsync()
    {
        var config = await _configurationService.GetTranslatorsConfigAsync();
        return config.Translators;
    }

    public async Task SetDefaultTranslatorAsync(string translatorName)
    {
        if (string.IsNullOrWhiteSpace(translatorName))
            throw new ArgumentException("Имя переводчика не может быть пустым", nameof(translatorName));

        var config = await _configurationService.GetTranslatorsConfigAsync();
        var translator = config.Translators.FirstOrDefault(t => t.Name == translatorName);

        if (translator == null)
            throw new ArgumentException($"Переводчик '{translatorName}' не найден");

        await _configurationService.SetSettingAsync("DefaultTranslator", translatorName);
    }

    public async Task<TranslatorConfig> GetDefaultTranslatorAsync()
    {
        return await _configurationService.GetDefaultTranslatorAsync();
    }
}
