using EnglishTextAnalyzer.Data.Context;
using EnglishTextAnalyzer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

public class ConfigurationService : IConfigurationService
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;
    private TranslatorsConfig? _translatorsConfig;

    public ConfigurationService(IConfiguration configuration, AppDbContext context)
    {
        _configuration = configuration;
        _context = context;
    }

    public async Task<TranslatorsConfig> GetTranslatorsConfigAsync()
    {
        if (_translatorsConfig == null)
        {
            _translatorsConfig = _configuration.Get<TranslatorsConfig>()
                                ?? new TranslatorsConfig();
        }
        return _translatorsConfig;
    }

    public async Task<string> GetSettingAsync(string key, string defaultValue = "")
    {
        var setting = await _context.Settings
            .FirstOrDefaultAsync(s => s.Key == key);

        return setting?.Value ?? defaultValue;
    }

    public async Task SetSettingAsync(string key, string value)
    {
        var setting = await _context.Settings
            .FirstOrDefaultAsync(s => s.Key == key);

        if (setting != null)
        {
            setting.Value = value;
            setting.UpdatedDate = DateTime.UtcNow;
        }
        else
        {
            setting = new AppSettings
            {
                Key = key,
                Value = value,
                UpdatedDate = DateTime.UtcNow
            };
            _context.Settings.Add(setting);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<TranslatorConfig> GetDefaultTranslatorAsync()
    {
        var config = await GetTranslatorsConfigAsync();
        var defaultTranslatorName = await GetSettingAsync("DefaultTranslator", "Cambridge Dictionary");

        return config.Translators.FirstOrDefault(t => t.Name == defaultTranslatorName)
               ?? config.Translators.FirstOrDefault(t => t.IsDefault)
               ?? config.Translators.First();
    }
}
