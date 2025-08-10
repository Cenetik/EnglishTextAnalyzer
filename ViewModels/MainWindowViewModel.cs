using EnglishTextAnalyzer.Models;
using EnglishTextAnalyzer.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.ViewModels;

/// <summary>
/// Главная ViewModel приложения
/// </summary>
public class MainWindowViewModel : BaseViewModel
{
    private readonly ITextProcessingService _textProcessingService;
    private readonly IConfigurationService _configurationService;
    private readonly IExportService _exportService;

    private string _loadedText = string.Empty;
    private string _statusText = "Готов к работе";
    private bool _isProcessing;
    private int _progressValue;
    private bool _isProgressVisible;
    private WordDictionaryViewModel _wordDictionary;

    public MainWindowViewModel(
        ITextProcessingService textProcessingService,
        IConfigurationService configurationService,
        IExportService exportService,
        WordDictionaryViewModel wordDictionaryViewModel)
    {
        _textProcessingService = textProcessingService;
        _configurationService = configurationService;
        _exportService = exportService;
        _wordDictionary = wordDictionaryViewModel;

        // Подписываемся на события словаря
        _wordDictionary.OnWordSelected += WordSelected;
        _wordDictionary.OnOpenUrl += OpenUrl;

        // Команды
        LoadFileCommand = new AsyncRelayCommand(ExecuteLoadFileAsync);
        ProcessTextCommand = new AsyncRelayCommand(ExecuteProcessTextAsync, () => !string.IsNullOrWhiteSpace(LoadedText) && !IsProcessing);
        ExportDictionaryCommand = new AsyncRelayCommand(ExecuteExportDictionaryAsync, () => WordDictionary.Words.Any());
        ClearTextCommand = new RelayCommand(ExecuteClearText, () => !string.IsNullOrWhiteSpace(LoadedText));
        OpenSettingsCommand = new RelayCommand(ExecuteOpenSettings);

        // Инициализация настроек окна
        _ = Task.Run(LoadWindowSettingsAsync);
    }

    #region Properties

    public string LoadedText
    {
        get => _loadedText;
        set
        {
            if (SetProperty(ref _loadedText, value))
            {
                ProcessTextCommand.RaiseCanExecuteChanged();
                ClearTextCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(TextLength));
                OnPropertyChanged(nameof(WordCount));
            }
        }
    }

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public bool IsProcessing
    {
        get => _isProcessing;
        set
        {
            if (SetProperty(ref _isProcessing, value))
            {
                ProcessTextCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public int ProgressValue
    {
        get => _progressValue;
        set => SetProperty(ref _progressValue, value);
    }

    public bool IsProgressVisible
    {
        get => _isProgressVisible;
        set => SetProperty(ref _isProgressVisible, value);
    }

    public WordDictionaryViewModel WordDictionary
    {
        get => _wordDictionary;
        set => SetProperty(ref _wordDictionary, value);
    }

    public int TextLength => LoadedText?.Length ?? 0;

    public int WordCount => string.IsNullOrWhiteSpace(LoadedText) ? 0 :
        LoadedText.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

    // Настройки окна
    private double _windowWidth = 1200;
    private double _windowHeight = 800;
    private double _windowX = 100;
    private double _windowY = 100;

    public double WindowWidth
    {
        get => _windowWidth;
        set
        {
            if (SetProperty(ref _windowWidth, value))
            {
                _ = Task.Run(() => SaveWindowSettingAsync("WindowWidth", value.ToString()));
            }
        }
    }

    public double WindowHeight
    {
        get => _windowHeight;
        set
        {
            if (SetProperty(ref _windowHeight, value))
            {
                _ = Task.Run(() => SaveWindowSettingAsync("WindowHeight", value.ToString()));
            }
        }
    }

    public double WindowX
    {
        get => _windowX;
        set
        {
            if (SetProperty(ref _windowX, value))
            {
                _ = Task.Run(() => SaveWindowSettingAsync("WindowX", value.ToString()));
            }
        }
    }

    public double WindowY
    {
        get => _windowY;
        set
        {
            if (SetProperty(ref _windowY, value))
            {
                _ = Task.Run(() => SaveWindowSettingAsync("WindowY", value.ToString()));
            }
        }
    }

    #endregion

    #region Commands

    public AsyncRelayCommand LoadFileCommand { get; }
    public AsyncRelayCommand ProcessTextCommand { get; }
    public AsyncRelayCommand ExportDictionaryCommand { get; }
    public RelayCommand ClearTextCommand { get; }
    public RelayCommand OpenSettingsCommand { get; }

    #endregion

    #region Events

    public event Action<string>? OnOpenFileDialog;
    public event Action<string>? OnSaveFileDialog;
    public event Action<string>? OnOpenUrl;
    public event Action? OnOpenSettingsDialog;
    public event Action<string, string>? OnShowMessage;

    #endregion

    #region Public Methods

    public void SetLoadedFile(string filePath, string content)
    {
        LoadedText = content;
        StatusText = $"Загружен файл: {Path.GetFileName(filePath)} ({content.Length} символов)";
    }

    #endregion

    #region Private Methods

    private async Task ExecuteLoadFileAsync()
    {
        OnOpenFileDialog?.Invoke("txt");
    }

    private async Task ExecuteProcessTextAsync()
    {
        if (string.IsNullOrWhiteSpace(LoadedText) || IsProcessing)
            return;

        try
        {
            IsProcessing = true;
            IsProgressVisible = true;
            ProgressValue = 0;
            StatusText = "Обработка текста...";

            var progress = new Progress<int>(value =>
            {
                ProgressValue = value;
            });

            var result = await _textProcessingService.ProcessTextAsync(LoadedText, progress);

            StatusText = $"Обработка завершена. Найдено {result.UniqueWords} уникальных слов из {result.TotalWords} общих.";

            // Добавляем слова в словарь
            await WordDictionary.AddOrUpdateWordsAsync(result.WordFrequencies, result.WordForms);

            ExportDictionaryCommand.RaiseCanExecuteChanged();
        }
        catch (Exception ex)
        {
            StatusText = $"Ошибка обработки: {ex.Message}";
            OnShowMessage?.Invoke("Ошибка", $"Не удалось обработать текст: {ex.Message}");
        }
        finally
        {
            IsProcessing = false;
            IsProgressVisible = false;
            ProgressValue = 0;
        }
    }

    private async Task ExecuteExportDictionaryAsync()
    {
        try
        {
            var words = WordDictionary.Words.Select(w => w.Model);
            var filePath = await _exportService.ExportToJsonAsync(words);

            StatusText = $"Словарь экспортирован: {Path.GetFileName(filePath)}";
            OnShowMessage?.Invoke("Экспорт завершен", $"Словарь сохранен в файл:\n{filePath}");
        }
        catch (Exception ex)
        {
            StatusText = $"Ошибка экспорта: {ex.Message}";
            OnShowMessage?.Invoke("Ошибка", $"Не удалось экспортировать словарь: {ex.Message}");
        }
    }

    private void ExecuteClearText()
    {
        LoadedText = string.Empty;
        StatusText = "Текст очищен";
    }

    private void ExecuteOpenSettings()
    {
        OnOpenSettingsDialog?.Invoke();
    }

    private void WordSelected(WordEntryViewModel? wordViewModel)
    {
        if (wordViewModel == null) return;

        // Можно добавить логику для подсветки слова в тексте
        StatusText = $"Выбрано слово: {wordViewModel.Word} (частота: {wordViewModel.Frequency})";
    }

    private void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            OnShowMessage?.Invoke("Ошибка", $"Не удалось открыть ссылку: {ex.Message}");
        }
    }

    private async Task LoadWindowSettingsAsync()
    {
        try
        {
            var width = await _configurationService.GetSettingAsync("WindowWidth", "1200");
            var height = await _configurationService.GetSettingAsync("WindowHeight", "800");
            var x = await _configurationService.GetSettingAsync("WindowX", "100");
            var y = await _configurationService.GetSettingAsync("WindowY", "100");

            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (double.TryParse(width, out var w)) _windowWidth = w;
                if (double.TryParse(height, out var h)) _windowHeight = h;
                if (double.TryParse(x, out var xPos)) _windowX = xPos;
                if (double.TryParse(y, out var yPos)) _windowY = yPos;

                OnPropertyChanged(nameof(WindowWidth));
                OnPropertyChanged(nameof(WindowHeight));
                OnPropertyChanged(nameof(WindowX));
                OnPropertyChanged(nameof(WindowY));
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки настроек окна: {ex.Message}");
        }
    }

    private async Task SaveWindowSettingAsync(string key, string value)
    {
        try
        {
            await _configurationService.SetSettingAsync(key, value);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения настройки {key}: {ex.Message}");
        }
    }

    // Добавляем в MainWindowViewModel

    public async Task ExportToFileAsync(string filePath)
    {
        try
        {
            var words = WordDictionary.Words.Select(w => w.Model);
            var extension = Path.GetExtension(filePath).ToLower();

            string exportedPath;
            if (extension == ".csv")
            {
                exportedPath = await _exportService.ExportToCsvAsync(words, filePath);
            }
            else
            {
                exportedPath = await _exportService.ExportToJsonAsync(words, filePath);
            }

            StatusText = $"Словарь экспортирован: {Path.GetFileName(exportedPath)}";
            OnShowMessage?.Invoke("Экспорт завершен", $"Словарь сохранен в файл:\n{exportedPath}");
        }
        catch (Exception ex)
        {
            StatusText = $"Ошибка экспорта: {ex.Message}";
            OnShowMessage?.Invoke("Ошибка", $"Не удалось экспортировать словарь: {ex.Message}");
        }
    }


    #endregion
}
