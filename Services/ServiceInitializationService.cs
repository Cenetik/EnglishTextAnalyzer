using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Services;

/// <summary>
/// Сервис для инициализации других сервисов при запуске
/// </summary>
public class ServiceInitializationService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;

    public ServiceInitializationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        // Инициализируем сервис лемматизации
        using var scope = _serviceProvider.CreateScope();
        var lemmatizationService = scope.ServiceProvider.GetRequiredService<ILemmatizationService>();

        if (!lemmatizationService.IsInitialized)
        {
            await lemmatizationService.InitializeAsync();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
