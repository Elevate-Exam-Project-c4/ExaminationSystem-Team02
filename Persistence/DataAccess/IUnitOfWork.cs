namespace exam_system.Persistence.DataAccess;

public interface IUnitOfWork : IAsyncDisposable
{
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}
