using EnglishTextAnalyzer.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

/// <summary>
/// Сервис для экспорта словаря
/// </summary>
public class ExportService : IExportService
{
    public async Task<string> ExportToJsonAsync(IEnumerable<WordEntry> words, string? filePath = null)
    {
        if (words == null)
            throw new ArgumentNullException(nameof(words));

        // Подготавливаем данные для экспорта
        var exportData = words.Select(w => new
        {
            Word = w.Word,
            Frequency = w.Frequency,
            Translation = w.Translation ?? string.Empty,
            WordForms = w.WordForms.Split(',', StringSplitOptions.RemoveEmptyEntries),
            CreatedDate = w.CreatedDate,
            UpdatedDate = w.UpdatedDate
        }).ToList();

        var json = JsonConvert.SerializeObject(exportData, Formatting.Indented);

        // Определяем путь для сохранения
        var exportPath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            $"english_dictionary_{DateTime.Now:yyyyMMdd_HHmmss}.json");

        await File.WriteAllTextAsync(exportPath, json, Encoding.UTF8);

        return exportPath;
    }

    public async Task<string> ExportToCsvAsync(IEnumerable<WordEntry> words, string? filePath = null)
    {
        if (words == null)
            throw new ArgumentNullException(nameof(words));

        var csv = new StringBuilder();
        csv.AppendLine("Word,Frequency,Translation,WordForms,CreatedDate,UpdatedDate");

        foreach (var word in words)
        {
            var translation = EscapeCsvField(word.Translation ?? string.Empty);
            var wordForms = EscapeCsvField(word.WordForms);

            csv.AppendLine($"{word.Word},{word.Frequency},{translation},{wordForms},{word.CreatedDate:yyyy-MM-dd HH:mm:ss},{word.UpdatedDate:yyyy-MM-dd HH:mm:ss}");
        }

        // Определяем путь для сохранения
        var exportPath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            $"english_dictionary_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        await File.WriteAllTextAsync(exportPath, csv.ToString(), Encoding.UTF8);

        return exportPath;
    }

    public async Task<bool> ValidateExportPathAsync(string filePath)
    {
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Проверяем, можем ли мы записать в файл
            await File.WriteAllTextAsync(filePath, string.Empty);
            File.Delete(filePath);

            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return string.Empty;

        // Если поле содержит запятые, кавычки или переносы строк, оборачиваем в кавычки
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        {
            // Экранируем кавычки, удваивая их
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }

        return field;
    }
}
