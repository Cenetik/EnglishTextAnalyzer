using EnglishTextAnalyzer.Data.Repositories;
using System;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Data;

/// <summary>
/// Интерфейс Unit of Work для управления транзакциями
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IWordRepository Words { get; }
    IRepository<Models.AppSettings> Settings { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
