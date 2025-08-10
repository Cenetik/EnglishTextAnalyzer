using EnglishTextAnalyzer.Data.Context;
using EnglishTextAnalyzer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Data.Repositories;

/// <summary>
/// Репозиторий для работы со словами
/// </summary>
public class WordRepository : Repository<WordEntry>, IWordRepository
{
    public WordRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<WordEntry?> GetByWordAsync(string word)
    {
        return await _dbSet.FirstOrDefaultAsync(w => w.Word == word.ToLower());
    }

    public async Task<IEnumerable<WordEntry>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        var lowerSearchTerm = searchTerm.ToLower();
        return await _dbSet
            .Where(w => w.Word.Contains(lowerSearchTerm) ||
                       (w.Translation != null && w.Translation.Contains(lowerSearchTerm)))
            .OrderBy(w => w.Word)
            .ToListAsync();
    }

    public async Task<IEnumerable<WordEntry>> GetOrderedByFrequencyAsync(bool descending = true)
    {
        if (descending)
            return await _dbSet.OrderByDescending(w => w.Frequency).ThenBy(w => w.Word).ToListAsync();
        else
            return await _dbSet.OrderBy(w => w.Frequency).ThenBy(w => w.Word).ToListAsync();
    }

    public async Task<IEnumerable<WordEntry>> GetOrderedAlphabeticallyAsync(bool descending = false)
    {
        if (descending)
            return await _dbSet.OrderByDescending(w => w.Word).ToListAsync();
        else
            return await _dbSet.OrderBy(w => w.Word).ToListAsync();
    }

    public async Task<bool> WordExistsAsync(string word)
    {
        return await _dbSet.AnyAsync(w => w.Word == word.ToLower());
    }

    public async Task UpdateFrequencyAsync(string word, int frequency)
    {
        var wordEntry = await GetByWordAsync(word);
        if (wordEntry != null)
        {
            wordEntry.Frequency = frequency;
            wordEntry.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task BulkUpdateAsync(Dictionary<string, int> wordFrequencies, Dictionary<string, List<string>> wordForms)
    {
        var existingWords = await _dbSet.ToListAsync();
        var existingWordDict = existingWords.ToDictionary(w => w.Word, w => w);

        var wordsToAdd = new List<WordEntry>();
        var wordsToUpdate = new List<WordEntry>();

        foreach (var kvp in wordFrequencies)
        {
            var word = kvp.Key.ToLower();
            var frequency = kvp.Value;
            var forms = wordForms.ContainsKey(kvp.Key) ? string.Join(",", wordForms[kvp.Key]) : word;

            if (existingWordDict.ContainsKey(word))
            {
                // Обновляем существующее слово
                var existingWord = existingWordDict[word];
                existingWord.Frequency += frequency; // Добавляем к существующей частоте
                existingWord.UpdatedDate = DateTime.UtcNow;

                // Объединяем формы слов
                var existingForms = existingWord.WordForms.Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
                var newForms = forms.Split(',', StringSplitOptions.RemoveEmptyEntries);
                existingForms.UnionWith(newForms);
                existingWord.WordForms = string.Join(",", existingForms);

                wordsToUpdate.Add(existingWord);
            }
            else
            {
                // Добавляем новое слово
                wordsToAdd.Add(new WordEntry
                {
                    Word = word,
                    Frequency = frequency,
                    WordForms = forms,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                });
            }
        }

        if (wordsToAdd.Any())
        {
            await _dbSet.AddRangeAsync(wordsToAdd);
        }

        await _context.SaveChangesAsync();
    }
}
