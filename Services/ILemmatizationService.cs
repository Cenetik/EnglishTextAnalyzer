using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

public interface ILemmatizationService
{
    Task<string> GetLemmaAsync(string word);
    Task<Dictionary<string, string>> GetLemmasAsync(IEnumerable<string> words);
    bool IsInitialized { get; }
    Task InitializeAsync();
}
