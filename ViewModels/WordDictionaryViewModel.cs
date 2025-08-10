using EnglishTextAnalyzer.Models;
using EnglishTextAnalyzer.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.ViewModels;

/// <summary>
/// ViewModel для управления словарем
/// </summary>
public class WordDictionaryViewModel : BaseViewModel
{
    private readonly IWordDictionaryService _wordDictionaryService;
    private readonly ITranslatorService _translatorService;
    private readonly IConfigurationService _configurationService;

    private ObservableCollection<WordEntryViewModel> _words = new();
    private ObservableCollection<WordEntryViewModel> _filteredWords = new();
    private WordEntryViewModel? _selectedWord;
    private string _searchText = string.Empty;
    private string _sortMode = "Alphabetical";
    private bool _isLoading;

    public WordDictionaryViewModel(
        IWordDictionaryService wordDictionaryService,
        ITranslatorService translatorService,
        IConfigurationService configurationService)
    {
        _wordDictionaryService = wordDictionaryService;
        _translatorService = translatorService;
        _configurationService = configurationService;

        // Команды
        SearchCommand = new RelayCommand(ExecuteSearch);
        ClearSearchCommand = new RelayCommand(ExecuteClearSearch, () => !string.IsNullOrEmpty(SearchText));
        DeleteWordCommand = new AsyncRelayCommand(ExecuteDeleteWordAsync, () => SelectedWord != null);
        OpenTranslatorCommand = new AsyncRelayCommand(ExecuteOpenTranslatorAsync, () => SelectedWord != null);
        RefreshCommand = new AsyncRelayCommand(ExecuteRefreshAsync);
        ClearDictionaryCommand = new AsyncRelayCommand(ExecuteClearDictionaryAsync, () => Words.Any());

        // Инициализация
        _ = Task.Run(LoadWordsAsync);
    }

    #region Properties

    public ObservableCollection<WordEntryViewModel> Words
    {
        get => _words;
        set => SetProperty(ref _words, value);
    }

    public ObservableCollection<WordEntryViewModel> FilteredWords
    {
        get => _filteredWords;
        set => SetProperty(ref _filteredWords, value);
    }

    public WordEntryViewModel? SelectedWord
    {
        get => _selectedWord;
        set
        {
            if (SetProperty(ref _selectedWord, value))
            {
                DeleteWordCommand.RaiseCanExecuteChanged();
                OpenTranslatorCommand.RaiseCanExecuteChanged();
                OnWordSelected?.Invoke(value);
            }
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ClearSearchCommand.RaiseCanExecuteChanged();
                ExecuteSearch();
            }
        }
    }

    public string SortMode
    {
        get => _sortMode;
        set
        {
            if (SetProperty(ref _sortMode, value))
            {
                _ = Task.Run(() => SaveSortModeAsync(value));
                ApplySort();
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public int TotalWords => Words.Count;
    public int FilteredWordsCount => FilteredWords.Count;

    #endregion

    #region Commands

    public RelayCommand SearchCommand { get; }
    public RelayCommand ClearSearchCommand { get; }
    public AsyncRelayCommand DeleteWordCommand { get; }
    public AsyncRelayCommand OpenTranslatorCommand { get; }
    public AsyncRelayCommand RefreshCommand { get; }
    public AsyncRelayCommand ClearDictionaryCommand { get; }

    #endregion

    #region Events

    public event Action<WordEntryViewModel?>? OnWordSelected;
    public event Action<string>? OnOpenUrl;

    #endregion

    #region Public Methods

    public async Task LoadWordsAsync()
    {
        try
        {
            IsLoading = true;

            var words = await _wordDictionaryService.GetWordsSortedAsync(SortMode);
            var wordViewModels = words.Select(w => new WordEntryViewModel(w)).ToList();

            // Обновляем UI в главном потоке
            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                Words.Clear();
                foreach (var word in wordViewModels)
                {
                    Words.Add(word);
                }

                ApplyFilter();
                OnPropertyChanged(nameof(TotalWords));
                ClearDictionaryCommand.RaiseCanExecuteChanged();
            });
        }
        catch (Exception ex)
        {
            // В реальном приложении здесь должно быть логирование
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки слов: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task AddOrUpdateWordsAsync(Dictionary<string, int> wordFrequencies, Dictionary<string, List<string>> wordForms)
    {
        try
        {
            await _wordDictionaryService.BulkSaveWordsAsync(wordFrequencies, wordForms);
            await LoadWordsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения слов: {ex.Message}");
            throw;
        }
    }

    #endregion

    #region Private Methods

    private void ExecuteSearch()
    {
        ApplyFilter();
    }

    private void ExecuteClearSearch()
    {
        SearchText = string.Empty;
    }

    private async Task ExecuteDeleteWordAsync()
    {
        if (SelectedWord == null) return;

        try
        {
            await _wordDictionaryService.DeleteWordAsync(SelectedWord.Word);
            Words.Remove(SelectedWord);
            ApplyFilter();
            OnPropertyChanged(nameof(TotalWords));
            ClearDictionaryCommand.RaiseCanExecuteChanged();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка удаления слова: {ex.Message}");
        }
    }

    private async Task ExecuteOpenTranslatorAsync()
    {
        if (SelectedWord == null) return;

        try
        {
            var url = await _translatorService.GetTranslationUrlAsync(SelectedWord.Word);
            OnOpenUrl?.Invoke(url);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка открытия переводчика: {ex.Message}");
        }
    }

    private async Task ExecuteRefreshAsync()
    {
        await LoadWordsAsync();
    }

    private async Task ExecuteClearDictionaryAsync()
    {
        try
        {
            await _wordDictionaryService.ClearDictionaryAsync();
            Words.Clear();
            ApplyFilter();
            OnPropertyChanged(nameof(TotalWords));
            ClearDictionaryCommand.RaiseCanExecuteChanged();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка очистки словаря: {ex.Message}");
        }
    }

    private void ApplyFilter()
    {
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? Words.ToList()
            : Words.Where(w => w.Word.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                              (w.Translation?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false))
                   .ToList();

        FilteredWords.Clear();
        foreach (var word in filtered)
        {
            FilteredWords.Add(word);
        }

        OnPropertyChanged(nameof(FilteredWordsCount));
    }

    private void ApplySort()
    {
        var sortedWords = SortMode.ToLower() switch
        {
            "frequency" => Words.OrderByDescending(w => w.Frequency).ThenBy(w => w.Word),
            "alphabetical" => Words.OrderBy(w => w.Word),
            _ => Words.OrderBy(w => w.Word)
        };

        var sortedList = sortedWords.ToList();
        Words.Clear();
        foreach (var word in sortedList)
        {
            Words.Add(word);
        }

        ApplyFilter();
    }

    private async Task SaveSortModeAsync(string sortMode)
    {
        try
        {
            await _configurationService.SetSettingAsync("SortMode", sortMode);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения режима сортировки: {ex.Message}");
        }
    }

    #endregion
}
