using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EnglishTextAnalyzer.Data;
using EnglishTextAnalyzer.Data.Context;
using EnglishTextAnalyzer.Data.Repositories;
using EnglishTextAnalyzer.Models;
using EnglishTextAnalyzer.Services;
using EnglishTextAnalyzer.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

namespace EnglishTextAnalyzer;

public partial class App : Application
{
    private IHost? _host;

    // Добавляем статическое свойство для доступа к сервисам
    public static IServiceProvider? Services { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Настройка DI контейнера
        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                config.AddJsonFile("translators.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                ConfigureServices(services, context.Configuration);
            })
            .Build();

        Services = _host.Services;

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindowViewModel = _host.Services.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new Views.MainWindow
            {
                DataContext = mainWindowViewModel
            };
            desktop.Exit += Desktop_Exit;
        }       
        
        base.OnFrameworkInitializationCompleted();
    }

    private void Desktop_Exit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        _host?.Dispose();
    }

    private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Конфигурация
        services.AddSingleton(configuration);

        var str = configuration.GetConnectionString("DefaultConnection");
        // База данных
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        // Репозитории и Unit of Work
        services.AddScoped<IWordRepository, WordRepository>();
        services.AddScoped<IRepository<AppSettings>, Repository<AppSettings>>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Бизнес-сервисы
        services.AddSingleton<ILemmatizationService, LemmatizationService>();
        services.AddSingleton<IStopWordsService, StopWordsService>();
        services.AddScoped<ITextProcessingService, TextProcessingService>();
        services.AddScoped<IWordDictionaryService, WordDictionaryService>();
        services.AddScoped<ITranslatorService, TranslatorService>();
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<IConfigurationService, ConfigurationService>();

        // ViewModels
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<WordDictionaryViewModel>();
        services.AddTransient<SettingsViewModel>();

        // Инициализация БД при старте
        services.AddHostedService<DatabaseInitializationService>();

        // Инициализация сервисов
        services.AddHostedService<ServiceInitializationService>();
    }
    
}
