using EnglishTextAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

/// <summary>
/// Сервис для обработки текста и анализа слов
/// </summary>
public class TextProcessingService : ITextProcessingService
{
    private readonly ILemmatizationService _lemmatizationService;
    private readonly IStopWordsService _stopWordsService;

    // Регулярное выражение для извлечения слов (только английские буквы)
    private static readonly Regex WordRegex = new(@"\b[a-zA-Z]+\b", RegexOptions.Compiled);

    public TextProcessingService(ILemmatizationService lemmatizationService, IStopWordsService stopWordsService)
    {
        _lemmatizationService = lemmatizationService;
        _stopWordsService = stopWordsService;
    }

    public async Task<TextProcessingResult> ProcessTextFileAsync(string filePath, IProgress<int>? progress = null)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        var fileInfo = new FileInfo(filePath);
        if (fileInfo.Length == 0)
            throw new InvalidOperationException("Файл пустой");

        var startTime = DateTime.UtcNow;
        var result = new TextProcessingResult();

        try
        {
            // Читаем файл по частям для больших файлов
            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            using var reader = new StreamReader(fileStream, Encoding.UTF8);

            const int bufferSize = 8192; // 8KB буфер
            var buffer = new char[bufferSize];
            var leftoverText = string.Empty;
            var totalBytesRead = 0L;
            var fileSize = fileInfo.Length;

            while (!reader.EndOfStream)
            {
                var bytesRead = await reader.ReadAsync(buffer, 0, bufferSize);
                totalBytesRead += bytesRead;

                var currentText = leftoverText + new string(buffer, 0, bytesRead);

                // Находим последний пробел, чтобы не разрезать слова
                var lastSpaceIndex = currentText.LastIndexOf(' ');

                string textToProcess;
                if (lastSpaceIndex > 0 && !reader.EndOfStream)
                {
                    textToProcess = currentText[..lastSpaceIndex];
                    leftoverText = currentText[(lastSpaceIndex + 1)..];
                }
                else
                {
                    textToProcess = currentText;
                    leftoverText = string.Empty;
                }

                await ProcessTextChunk(textToProcess, result);

                // Обновляем прогресс
                var progressPercentage = (int)((double)totalBytesRead / fileSize * 100);
                progress?.Report(progressPercentage);
            }

            // Обрабатываем оставшийся текст
            if (!string.IsNullOrEmpty(leftoverText))
            {
                await ProcessTextChunk(leftoverText, result);
            }

            result.ProcessingTime = DateTime.UtcNow - startTime;
            result.UniqueWords = result.WordFrequencies.Count;

            return result;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ошибка при обработке файла: {ex.Message}", ex);
        }
    }

    public async Task<TextProcessingResult> ProcessTextAsync(string text, IProgress<int>? progress = null)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Текст не может быть пустым", nameof(text));

        var startTime = DateTime.UtcNow;
        var result = new TextProcessingResult();

        await ProcessTextChunk(text, result);

        result.ProcessingTime = DateTime.UtcNow - startTime;
        result.UniqueWords = result.WordFrequencies.Count;

        progress?.Report(100);

        return result;
    }

    private async Task ProcessTextChunk(string text, TextProcessingResult result)
    {
        // Извлекаем все слова из текста
        var matches = WordRegex.Matches(text);

        foreach (Match match in matches)
        {
            var originalWord = match.Value;
            var lowerWord = originalWord.ToLower();

            // Пропускаем короткие слова (менее 2 символов) и служебные слова
            if (lowerWord.Length < 2 || _stopWordsService.IsStopWord(lowerWord))
                continue;

            result.TotalWords++;

            // Получаем лемму (базовую форму) слова
            var lemma = await _lemmatizationService.GetLemmaAsync(lowerWord);

            // Обновляем частоту
            if (result.WordFrequencies.ContainsKey(lemma))
            {
                result.WordFrequencies[lemma]++;
            }
            else
            {
                result.WordFrequencies[lemma] = 1;
            }

            // Сохраняем все формы слова
            if (!result.WordForms.ContainsKey(lemma))
            {
                result.WordForms[lemma] = new List<string>();
            }

            if (!result.WordForms[lemma].Contains(originalWord.ToLower()))
            {
                result.WordForms[lemma].Add(originalWord.ToLower());
            }
        }
    }
}
