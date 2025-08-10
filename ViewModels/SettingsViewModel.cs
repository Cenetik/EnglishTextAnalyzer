using EnglishTextAnalyzer.Models;
using EnglishTextAnalyzer.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.ViewModels;

/// <summary>
/// ViewModel для окна настроек
/// </summary>
public class SettingsViewModel : BaseViewModel
{
    private readonly ITranslatorService _translatorService;
    private readonly IConfigurationService _configurationService;

    private ObservableCollection<TranslatorConfig> _availableTranslators = new();
    private TranslatorConfig? _selectedTranslator;
    private string _defaultTranslatorName = string.Empty;

    public SettingsViewModel(ITranslatorService translatorService, IConfigurationService configurationService)
    {
        _translatorService = translatorService;
        _configurationService = configurationService;

        // Команды
        SaveCommand = new AsyncRelayCommand(ExecuteSaveAsync);
        CancelCommand = new RelayCommand(ExecuteCancel);
        ResetCommand = new AsyncRelayCommand(ExecuteResetAsync);

        // Загрузка данных
        _ = Task.Run(LoadSettingsAsync);
    }

    #region Properties

    public ObservableCollection<TranslatorConfig> AvailableTranslators
    {
        get => _availableTranslators;
        set => SetProperty(ref _availableTranslators, value);
    }

    public TranslatorConfig? SelectedTranslator
    {
        get => _selectedTranslator;
        set => SetProperty(ref _selectedTranslator, value);
    }

    public string DefaultTranslatorName
    {
        get => _defaultTranslatorName;
        set => SetProperty(ref _defaultTranslatorName, value);
    }

    #endregion

    #region Commands

    public AsyncRelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }
    public AsyncRelayCommand ResetCommand { get; }

    #endregion

    #region Events

    public event Action? OnClose;
    public event Action<string, string>? OnShowMessage;

    #endregion

    #region Private Methods

    private async Task LoadSettingsAsync()
    {
        try
        {
            var translators = await _translatorService.GetAvailableTranslatorsAsync();
            var defaultTranslator = await _translatorService.GetDefaultTranslatorAsync();

            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                AvailableTranslators.Clear();
                foreach (var translator in translators)
                {
                    AvailableTranslators.Add(translator);
                }

                SelectedTranslator = AvailableTranslators.FirstOrDefault(t => t.Name == defaultTranslator.Name);
                DefaultTranslatorName = defaultTranslator.Name;
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки настроек: {ex.Message}");
        }
    }

    private async Task ExecuteSaveAsync()
    {
        try
        {
            if (SelectedTranslator != null)
            {
                await _translatorService.SetDefaultTranslatorAsync(SelectedTranslator.Name);
                OnShowMessage?.Invoke("Настройки", "Настройки сохранены успешно");
            }

            OnClose?.Invoke();
        }
        catch (Exception ex)
        {
            OnShowMessage?.Invoke("Ошибка", $"Не удалось сохранить настройки: {ex.Message}");
        }
    }

    private void ExecuteCancel()
    {
        OnClose?.Invoke();
    }

    private async Task ExecuteResetAsync()
    {
        try
        {
            // Сбрасываем к настройкам по умолчанию
            var defaultTranslator = AvailableTranslators.FirstOrDefault(t => t.IsDefault);
            if (defaultTranslator != null)
            {
                SelectedTranslator = defaultTranslator;
                await _translatorService.SetDefaultTranslatorAsync(defaultTranslator.Name);
                OnShowMessage?.Invoke("Настройки", "Настройки сброшены к значениям по умолчанию");
            }
        }
        catch (Exception ex)
        {
            OnShowMessage?.Invoke("Ошибка", $"Не удалось сбросить настройки: {ex.Message}");
        }
    }

    #endregion
}
