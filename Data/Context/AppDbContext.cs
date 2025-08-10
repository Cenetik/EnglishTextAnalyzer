using EnglishTextAnalyzer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Data.Context;

/// <summary>
/// Контекст базы данных приложения
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<WordEntry> Words { get; set; }
    public DbSet<AppSettings> Settings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка индексов для производительности
        modelBuilder.Entity<WordEntry>(entity =>
        {
            entity.HasIndex(e => e.Word)
                  .IsUnique()
                  .HasDatabaseName("IX_Words_Word");

            entity.HasIndex(e => e.Frequency)
                  .HasDatabaseName("IX_Words_Frequency");

            entity.HasIndex(e => e.CreatedDate)
                  .HasDatabaseName("IX_Words_CreatedDate");
        });

        modelBuilder.Entity<AppSettings>(entity =>
        {
            entity.HasIndex(e => e.Key)
                  .IsUnique()
                  .HasDatabaseName("IX_Settings_Key");
        });

        // Начальные данные для настроек
        modelBuilder.Entity<AppSettings>().HasData(
            new AppSettings { Id = 1, Key = "WindowWidth", Value = "1200" },
            new AppSettings { Id = 2, Key = "WindowHeight", Value = "800" },
            new AppSettings { Id = 3, Key = "WindowX", Value = "100" },
            new AppSettings { Id = 4, Key = "WindowY", Value = "100" },
            new AppSettings { Id = 5, Key = "DefaultTranslator", Value = "Cambridge Dictionary" },
            new AppSettings { Id = 6, Key = "SortMode", Value = "Alphabetical" }
        );
    }

    /// <summary>
    /// Инициализация базы данных при первом запуске
    /// </summary>
    public async Task InitializeDatabaseAsync()
    {
        try
        {
            await Database.EnsureCreatedAsync();
            await Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            // Логирование ошибки (можно добавить логгер позже)
            throw new InvalidOperationException("Ошибка инициализации базы данных", ex);
        }
    }
}
