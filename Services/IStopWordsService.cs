using System.Collections.Generic;

namespace EnglishTextAnalyzer.Services;

public interface IStopWordsService
{
    bool IsStopWord(string word);
    IReadOnlySet<string> GetStopWords();
    void AddStopWord(string word);
    void RemoveStopWord(string word);
}
