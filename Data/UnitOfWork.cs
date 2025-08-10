using EnglishTextAnalyzer.Data.Context;
using EnglishTextAnalyzer.Data.Repositories;
using EnglishTextAnalyzer.Models;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading.Tasks;

namespace EnglishTextAnalyzer.Data;

/// <summary>
/// Реализация Unit of Work
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;

    // Lazy-инициализация репозиториев
    private IWordRepository? _wordRepository;
    private IRepository<AppSettings>? _settingsRepository;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        
    }

    public IWordRepository Words =>
        _wordRepository ??= new WordRepository(_context);

    public IRepository<AppSettings> Settings =>
        _settingsRepository ??= new Repository<AppSettings>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
