using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

/// <summary>
/// Сервис лемматизации с использованием простых правил и кэширования
/// Для production рекомендуется использовать Stanford.NLP.NET или подобные библиотеки
/// </summary>
public class LemmatizationService : ILemmatizationService
{
    private readonly ConcurrentDictionary<string, string> _lemmaCache = new();
    private readonly Dictionary<string, string> _irregularVerbs;
    private readonly Dictionary<string, string> _irregularNouns;
    private bool _isInitialized = false;

    public bool IsInitialized => _isInitialized;

    public LemmatizationService()
    {
        // Неправильные глаголы
        _irregularVerbs = new Dictionary<string, string>
        {
            {"was", "be"}, {"were", "be"}, {"been", "be"}, {"being", "be"},
            {"had", "have"}, {"has", "have"}, {"having", "have"},
            {"did", "do"}, {"does", "do"}, {"doing", "do"}, {"done", "do"},
            {"went", "go"}, {"goes", "go"}, {"going", "go"}, {"gone", "go"},
            {"came", "come"}, {"comes", "come"}, {"coming", "come"},
            {"saw", "see"}, {"sees", "see"}, {"seeing", "see"}, {"seen", "see"},
            {"took", "take"}, {"takes", "take"}, {"taking", "take"}, {"taken", "take"},
            {"got", "get"}, {"gets", "get"}, {"getting", "get"}, {"gotten", "get"},
            {"made", "make"}, {"makes", "make"}, {"making", "make"},
            {"said", "say"}, {"says", "say"}, {"saying", "say"},
            {"thought", "think"}, {"thinks", "think"}, {"thinking", "think"},
            {"knew", "know"}, {"knows", "know"}, {"knowing", "know"}, {"known", "know"},
            {"found", "find"}, {"finds", "find"}, {"finding", "find"},
            {"gave", "give"}, {"gives", "give"}, {"giving", "give"}, {"given", "give"},
            {"told", "tell"}, {"tells", "tell"}, {"telling", "tell"},
            {"felt", "feel"}, {"feels", "feel"}, {"feeling", "feel"},
            {"left", "leave"}, {"leaves", "leave"}, {"leaving", "leave"},
            {"put", "put"}, {"puts", "put"}, {"putting", "put"},
            {"ran", "run"}, {"runs", "run"}, {"running", "run"},
            {"brought", "bring"}, {"brings", "bring"}, {"bringing", "bring"},
            {"bought", "buy"}, {"buys", "buy"}, {"buying", "buy"}
        };

        // Неправильные существительные
        _irregularNouns = new Dictionary<string, string>
        {
            {"children", "child"}, {"men", "man"}, {"women", "woman"},
            {"people", "person"}, {"feet", "foot"}, {"teeth", "tooth"},
            {"mice", "mouse"}, {"geese", "goose"}, {"oxen", "ox"},
            {"sheep", "sheep"}, {"deer", "deer"}, {"fish", "fish"},
            {"species", "species"}, {"series", "series"}
        };
    }

    public Task InitializeAsync()
    {
        _isInitialized = true;
        return Task.CompletedTask;
    }

    public async Task<string> GetLemmaAsync(string word)
    {
        if (string.IsNullOrWhiteSpace(word))
            return word;

        var lowerWord = word.ToLower();

        // Проверяем кэш
        if (_lemmaCache.TryGetValue(lowerWord, out var cachedLemma))
            return cachedLemma;

        var lemma = GetLemma(lowerWord);
        _lemmaCache.TryAdd(lowerWord, lemma);

        return lemma;
    }

    public async Task<Dictionary<string, string>> GetLemmasAsync(IEnumerable<string> words)
    {
        var result = new Dictionary<string, string>();

        foreach (var word in words)
        {
            result[word] = await GetLemmaAsync(word);
        }

        return result;
    }

    private string GetLemma(string word)
    {
        // Проверяем неправильные глаголы
        if (_irregularVerbs.TryGetValue(word, out var irregularVerb))
            return irregularVerb;

        // Проверяем неправильные существительные
        if (_irregularNouns.TryGetValue(word, out var irregularNoun))
            return irregularNoun;

        // Простые правила лемматизации

        // Окончания глаголов
        if (word.EndsWith("ies") && word.Length > 3)
            return word[..^3] + "y";

        if (word.EndsWith("ied") && word.Length > 3)
            return word[..^3] + "y";

        if (word.EndsWith("ing") && word.Length > 3)
        {
            var stem = word[..^3];
            // Если основа заканчивается на удвоенную согласную, убираем одну
            if (stem.Length > 1 && stem[^1] == stem[^2] &&
                "bcdfghjklmnpqrstvwxz".Contains(stem[^1]))
            {
                return stem[..^1];
            }
            return stem;
        }

        if (word.EndsWith("ed") && word.Length > 2)
        {
            var stem = word[..^2];
            // Если основа заканчивается на удвоенную согласную, убираем одну
            if (stem.Length > 1 && stem[^1] == stem[^2] &&
                "bcdfghjklmnpqrstvwxz".Contains(stem[^1]))
            {
                return stem[..^1];
            }
            return stem;
        }

        if (word.EndsWith("s") && word.Length > 1 && !word.EndsWith("ss"))
        {
            // Проверяем, не является ли это формой глагола в 3-м лице
            if (word.EndsWith("es"))
            {
                var stem = word[..^2];
                if (stem.EndsWith("ch") || stem.EndsWith("sh") || stem.EndsWith("x") ||
                    stem.EndsWith("z") || stem.EndsWith("s"))
                    return stem;
            }
            return word[..^1];
        }

        // Окончания прилагательных
        if (word.EndsWith("er") && word.Length > 2)
        {
            // Простая проверка на сравнительную степень
            var stem = word[..^2];
            if (stem.Length > 2)
                return stem;
        }

        if (word.EndsWith("est") && word.Length > 3)
        {
            // Простая проверка на превосходную степень
            var stem = word[..^3];
            if (stem.Length > 2)
                return stem;
        }

        return word;
    }
}
