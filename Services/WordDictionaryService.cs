using EnglishTextAnalyzer.Data;
using EnglishTextAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

public class WordDictionaryService : IWordDictionaryService
{
    private readonly IUnitOfWork _unitOfWork;

    public WordDictionaryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<WordEntry>> GetAllWordsAsync()
    {
        return await _unitOfWork.Words.GetAllAsync();
    }

    public async Task<WordEntry?> GetWordAsync(string word)
    {
        return await _unitOfWork.Words.GetByWordAsync(word);
    }

    public async Task SaveWordAsync(WordEntry word)
    {
        var existingWord = await _unitOfWork.Words.GetByWordAsync(word.Word);

        if (existingWord != null)
        {
            existingWord.Frequency = word.Frequency;
            existingWord.Translation = word.Translation;
            existingWord.WordForms = word.WordForms;
            existingWord.UpdatedDate = DateTime.UtcNow;
            _unitOfWork.Words.Update(existingWord);
        }
        else
        {
            await _unitOfWork.Words.AddAsync(word);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteWordAsync(string word)
    {
        var wordEntry = await _unitOfWork.Words.GetByWordAsync(word);
        if (wordEntry != null)
        {
            _unitOfWork.Words.Remove(wordEntry);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<WordEntry>> SearchWordsAsync(string searchTerm)
    {
        return await _unitOfWork.Words.SearchAsync(searchTerm);
    }

    public async Task ClearDictionaryAsync()
    {
        var allWords = await _unitOfWork.Words.GetAllAsync();
        _unitOfWork.Words.RemoveRange(allWords);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<WordEntry>> GetWordsSortedAsync(string sortMode)
    {
        return sortMode.ToLower() switch
        {
            "frequency" => await _unitOfWork.Words.GetOrderedByFrequencyAsync(),
            "alphabetical" => await _unitOfWork.Words.GetOrderedAlphabeticallyAsync(),
            _ => await _unitOfWork.Words.GetOrderedAlphabeticallyAsync()
        };
    }

    public async Task BulkSaveWordsAsync(Dictionary<string, int> wordFrequencies, Dictionary<string, List<string>> wordForms)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            await _unitOfWork.Words.BulkUpdateAsync(wordFrequencies, wordForms);
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
