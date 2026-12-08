namespace exam_system.Persistence.DataAccess;

using System.Data;
public interface IUnitOfWork 
{
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(
    IsolationLevel isolationLevel,
    CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);
}
