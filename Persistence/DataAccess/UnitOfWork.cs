using exam_system.Persistence.Context;

namespace exam_system.Persistence.DataAccess;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;


    public UnitOfWork(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public Task<int> CompleteAsync(CancellationToken cancellationToken = default) => _dbContext.SaveChangesAsync(cancellationToken);

    public ValueTask DisposeAsync() => _dbContext.DisposeAsync();
}
