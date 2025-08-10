using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using EnglishTextAnalyzer.ViewModels;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();       

        // Подписываемся на события ViewModel
        DataContextChanged += OnDataContextChanged;

        // Обработка закрытия окна для сохранения настроек
        Closing += OnWindowClosing;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.OnOpenFileDialog += OnOpenFileDialog;
            viewModel.OnSaveFileDialog += OnSaveFileDialog;
            viewModel.OnOpenUrl += OnOpenUrl;
            viewModel.OnOpenSettingsDialog += OnOpenSettingsDialog;
            viewModel.OnShowMessage += OnShowMessage;

            // Подписываемся на события словаря для подсветки текста
            viewModel.WordDictionary.OnWordSelected += OnWordSelected;
        }
    }

    private void OnWindowClosing(object? sender, WindowClosingEventArgs e)
    {
        // Сохраняем позицию и размер окна
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.WindowX = Position.X;
            viewModel.WindowY = Position.Y;
            viewModel.WindowWidth = Width;
            viewModel.WindowHeight = Height;
        }
    }

    private void OnWordSelected(WordEntryViewModel? wordViewModel)
    {
        if (wordViewModel == null) return;

        // Подсвечиваем слово в тексте
        HighlightWordInText(wordViewModel.Word);
    }

    private void HighlightWordInText(string word)
    {
        // Находим TextBox с текстом
        var textBox = this.FindControl<TextBox>("LoadedTextBox");
        if (textBox == null) return;

        var text = textBox.Text ?? string.Empty;
        if (string.IsNullOrEmpty(text)) return;

        // Ищем первое вхождение слова (с учетом границ слов)
        var pattern = $@"\b{Regex.Escape(word)}\b";
        var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);

        if (match.Success)
        {
            // Устанавливаем курсор на найденное слово
            textBox.SelectionStart = match.Index;
            textBox.SelectionEnd = match.Index + match.Length;
            textBox.Focus();
        }
    }

    private async void OnOpenFileDialog(string fileType)
    {
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Выберите текстовый файл",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("Текстовые файлы")
                    {
                        Patterns = new[] { "*.txt" },
                        MimeTypes = new[] { "text/plain" }
                    },
                    new FilePickerFileType("Все файлы")
                    {
                        Patterns = new[] { "*.*" }
                    }
                }
            });

            if (files.Count > 0)
            {
                var file = files[0];
                var filePath = file.Path.LocalPath;

                // Проверяем размер файла
                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 10 * 1024 * 1024) // 10MB
                {
                    var result = await ShowConfirmationDialog("Большой файл",
                        $"Файл имеет размер {fileInfo.Length / 1024 / 1024:F1} МБ. " +
                        "Обработка может занять много времени. Продолжить?");

                    if (!result) return;
                }

                var content = await File.ReadAllTextAsync(filePath);

                if (DataContext is MainWindowViewModel viewModel)
                {
                    viewModel.SetLoadedFile(filePath, content);
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            await ShowErrorMessage("Ошибка доступа", "Нет прав доступа к выбранному файлу.");
        }
        catch (IOException ex)
        {
            await ShowErrorMessage("Ошибка ввода-вывода", $"Не удалось прочитать файл: {ex.Message}");
        }
        catch (Exception ex)
        {
            await ShowErrorMessage("Ошибка загрузки файла", ex.Message);
        }
    }

    private async void OnSaveFileDialog(string defaultFileName)
    {
        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Сохранить словарь",
                SuggestedFileName = defaultFileName,
                DefaultExtension = "json",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("JSON файлы")
                    {
                        Patterns = new[] { "*.json" },
                        MimeTypes = new[] { "application/json" }
                    },
                    new FilePickerFileType("CSV файлы")
                    {
                        Patterns = new[] { "*.csv" },
                        MimeTypes = new[] { "text/csv" }
                    }
                }
            });

            if (file != null && DataContext is MainWindowViewModel viewModel)
            {
                // Логика экспорта в выбранный файл
                await viewModel.ExportToFileAsync(file.Path.LocalPath);
            }
        }
        catch (Exception ex)
        {
            await ShowErrorMessage("Ошибка сохранения", ex.Message);
        }
    }

    private void OnOpenUrl(string url)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            };
            Process.Start(psi);
        }
        catch (Exception ex)
        {
            _ = ShowErrorMessage("Ошибка", $"Не удалось открыть ссылку: {ex.Message}");
        }
    }

    private async void OnOpenSettingsDialog()
    {
        var settingsWindow = new SettingsWindow
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        await settingsWindow.ShowDialog(this);
    }

    private async void OnShowMessage(string title, string message)
    {
        await ShowMessageDialog(title, message);
    }

    private bool result = false;
    private Window showConfirmationDialog;
    private async Task<bool> ShowConfirmationDialog(string title, string message)
    {
        result = false;

        var buttonYes = new Button()
        {
            Content = "Да",
            Width = 80,
            Margin = new Avalonia.Thickness(5),
        };
        buttonYes.Click += ButtonYes_Click;

        var buttonNo = new Button()
        {
            Content = "Нет",
            Width = 80,
            Margin = new Avalonia.Thickness(5),
        };
        buttonNo.Click += ButtonNo_Click;

        showConfirmationDialog = new Window
        {
            Title = title,
            Width = 400,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20),
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        Margin = new Avalonia.Thickness(0, 0, 0, 20)
                    },
                    new StackPanel
                    {
                        Orientation = Avalonia.Layout.Orientation.Horizontal,
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        Children =
                        {
                            buttonYes,
                            buttonNo
                        }
                    }
                }
            }
        };

        await showConfirmationDialog.ShowDialog(this);
        return result;
    }

    private void ButtonNo_Click(object? sender, RoutedEventArgs e)
    {
        result = false; showConfirmationDialog.Close();
    }

    private void ButtonYes_Click(object? sender, RoutedEventArgs e)
    {
        result = true; showConfirmationDialog.Close();
    }

    private Window showMessageDialog;
    private async Task ShowMessageDialog(string title, string message)
    {
        var buttonOk = new Button
        {
            Content = "OK",
            Width = 80,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
        };
        buttonOk.Click += ButtonOk_Click;

        showMessageDialog = new Window
        {
            Title = title,
            Width = 400,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20),
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        Margin = new Avalonia.Thickness(0, 0, 0, 20)
                    },
                    buttonOk
                }
            }
        };

        await showMessageDialog.ShowDialog(this);
    }

    private void ButtonOk_Click(object? sender, RoutedEventArgs e)
    {
        showMessageDialog.Close();
    }

    private async Task ShowErrorMessage(string title, string message)
    {
        await ShowMessageDialog($"Ошибка: {title}", message);
    }

    private async void OnExitClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void OnAboutClick(object? sender, RoutedEventArgs e)
    {
        await ShowMessageDialog("О программе",
            "English Text Analyzer v1.0\n\n" +
            "Программа для анализа английского текста\n" +
            "и создания словаря с частотой употребления слов.\n\n" +
            "Возможности:\n" +
            "• Загрузка и анализ текстовых файлов\n" +
            "• Лемматизация и фильтрация служебных слов\n" +
            "• Создание словаря с частотой употребления\n" +
            "• Интеграция с онлайн-переводчиками\n" +
            "• Экспорт словаря в JSON/CSV формат\n\n" +
            "Разработано с использованием Avalonia UI и C#.");
    }
}
