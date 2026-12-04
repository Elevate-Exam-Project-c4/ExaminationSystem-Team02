using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace exam_system.Persistence.DataAccess;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    private IDbContextTransaction? _currentTransaction;

    public Task<int> CompleteAsync(CancellationToken cancellationToken = default) 
        => dbContext.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
            throw new InvalidOperationException("A transaction is already active.");
        _currentTransaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(
    IsolationLevel isolationLevel,
    CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
        {
            throw new InvalidOperationException(
                "A transaction is already active.");
        }

        _currentTransaction =
            await dbContext.Database.BeginTransactionAsync(
                isolationLevel,
                cancellationToken);
    }
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            throw new InvalidOperationException("No actvie transaction exist");

        await _currentTransaction.CommitAsync(cancellationToken);
        await _currentTransaction.DisposeAsync();
        _currentTransaction = null;
    }


    public async Task RollbackAsync(
        CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await _currentTransaction.RollbackAsync(cancellationToken);
        }
        catch (InvalidOperationException)
            when (_currentTransaction.GetDbTransaction().Connection is null)
        {
            // The transaction has already completed.
        }
        finally
        {
            try
            {
                await _currentTransaction.DisposeAsync();
            }
            finally
            {
                _currentTransaction = null;
                dbContext.ChangeTracker.Clear();
            }
        }
    }
}
