using System.Collections.Generic;
using System.Linq;

namespace EnglishTextAnalyzer.Services;

/// <summary>
/// Сервис для работы со стоп-словами (служебными словами)
/// </summary>
public class StopWordsService : IStopWordsService
{
    private readonly HashSet<string> _stopWords;

    public StopWordsService()
    {
        _stopWords = new HashSet<string>
        {
            // Артикли
            "a", "an", "the",
            
            // Предлоги
            "in", "on", "at", "by", "for", "with", "without", "to", "from", "up", "down",
            "over", "under", "above", "below", "between", "among", "through", "during",
            "before", "after", "since", "until", "of", "off", "into", "onto", "upon",
            
            // Союзы
            "and", "or", "but", "so", "yet", "nor", "because", "since", "as", "if",
            "unless", "while", "when", "where", "although", "though", "however",
            "therefore", "moreover", "furthermore", "nevertheless",
            
            // Местоимения
            "i", "you", "he", "she", "it", "we", "they", "me", "him", "her", "us", "them",
            "my", "your", "his", "her", "its", "our", "their", "mine", "yours", "hers",
            "ours", "theirs", "myself", "yourself", "himself", "herself", "itself",
            "ourselves", "yourselves", "themselves", "this", "that", "these", "those",
            "who", "whom", "whose", "which", "what", "where", "when", "why", "how",
            
            // Вспомогательные глаголы
            "am", "is", "are", "was", "were", "be", "been", "being", "have", "has", "had",
            "having", "do", "does", "did", "doing", "will", "would", "shall", "should",
            "may", "might", "can", "could", "must", "ought",
            
            // Наречия и другие служебные слова
            "not", "no", "yes", "very", "too", "also", "just", "only", "even", "still",
            "already", "yet", "again", "once", "twice", "here", "there", "now", "then",
            "today", "tomorrow", "yesterday", "always", "never", "sometimes", "often",
            "usually", "rarely", "seldom", "hardly", "nearly", "almost", "quite",
            "rather", "pretty", "much", "many", "more", "most", "less", "least",
            "few", "little", "some", "any", "all", "every", "each", "both", "either",
            "neither", "another", "other", "such", "same", "different", "new", "old",
            "first", "last", "next", "previous", "good", "bad", "big", "small", "long",
            "short", "high", "low", "right", "left", "true", "false"
        };
    }

    public bool IsStopWord(string word)
    {
        return _stopWords.Contains(word?.ToLower() ?? string.Empty);
    }

    public IReadOnlySet<string> GetStopWords()
    {
        return _stopWords.ToHashSet();
    }

    public void AddStopWord(string word)
    {
        if (!string.IsNullOrWhiteSpace(word))
        {
            _stopWords.Add(word.ToLower());
        }
    }

    public void RemoveStopWord(string word)
    {
        if (!string.IsNullOrWhiteSpace(word))
        {
            _stopWords.Remove(word.ToLower());
        }
    }
}
