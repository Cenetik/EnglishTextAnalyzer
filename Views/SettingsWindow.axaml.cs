using Avalonia.Controls;
using EnglishTextAnalyzer.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EnglishTextAnalyzer.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();       
        
        // Получаем ViewModel через DI
        if (App.Services != null)
        {
            DataContext = App.Services.GetService<SettingsViewModel>();

            if (DataContext is SettingsViewModel viewModel)
            {
                viewModel.OnClose += Close;
                viewModel.OnShowMessage += OnShowMessage;
            }
        }
    }

    private async void OnShowMessage(string title, string message)
    {
        var buttonOk = new Button();
        buttonOk.Content = "OK";
        buttonOk.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        buttonOk.Click += Button_Click;

        var messageBox = new Window
        {
            Title = title,
            Width = 350,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20),
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        Margin = new Avalonia.Thickness(0, 0, 0, 15)
                    },
                    buttonOk
                }
            }
        };

        await messageBox.ShowDialog(this);
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ((Window)((Button)sender!).Parent!.Parent!).Close();
    }
}
