using EnglishTextAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services
{
    public interface IWordDictionaryService
    {
        Task<IEnumerable<WordEntry>> GetAllWordsAsync();
        Task<WordEntry?> GetWordAsync(string word);
        Task SaveWordAsync(WordEntry word);
        Task DeleteWordAsync(string word);
        Task<IEnumerable<WordEntry>> SearchWordsAsync(string searchTerm);
        Task ClearDictionaryAsync();
        Task<IEnumerable<WordEntry>> GetWordsSortedAsync(string sortMode);
        Task BulkSaveWordsAsync(Dictionary<string, int> wordFrequencies, Dictionary<string, List<string>> wordForms);
    }
}
