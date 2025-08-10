using EnglishTextAnalyzer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Data.Repositories;

/// <summary>
/// Интерфейс репозитория для работы со словами
/// </summary>
public interface IWordRepository : IRepository<WordEntry>
{
    Task<WordEntry?> GetByWordAsync(string word);
    Task<IEnumerable<WordEntry>> SearchAsync(string searchTerm);
    Task<IEnumerable<WordEntry>> GetOrderedByFrequencyAsync(bool descending = true);
    Task<IEnumerable<WordEntry>> GetOrderedAlphabeticallyAsync(bool descending = false);
    Task<bool> WordExistsAsync(string word);
    Task UpdateFrequencyAsync(string word, int frequency);
    Task BulkUpdateAsync(Dictionary<string, int> wordFrequencies, Dictionary<string, List<string>> wordForms);
}
