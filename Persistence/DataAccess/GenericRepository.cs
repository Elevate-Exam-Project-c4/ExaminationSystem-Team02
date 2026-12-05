using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess;

public sealed class GenericRepository<TEntity>
    : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    private readonly DbSet<TEntity> _entities;

    public GenericRepository(AppDbContext dbContext)
    {
        _entities = dbContext.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await GetByIdAsync(
            new object[] { id },
            cancellationToken);
    }

    public async Task<TEntity?> GetByIdAsync(
        object[] keyValues,
        CancellationToken cancellationToken = default)
    {
        return await _entities.FindAsync(
            keyValues,
            cancellationToken);
    }

    public IQueryable<TEntity> GetAll()
    {
        return _entities;
    }

    public IQueryable<TEntity> GetAllAsync()
    {
        return _entities;
    }

    public async Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        entity.CreatedAt = now;
        entity.UpdatedAt = now;

        await _entities.AddAsync(
            entity,
            cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default)
    {
        var items = entities.ToList();

        var now = DateTime.UtcNow;

        foreach (var entity in items)
        {
            entity.CreatedAt = now;
            entity.UpdatedAt = now;
        }

        await _entities.AddRangeAsync(
            items,
            cancellationToken);
    }

    public void Update(TEntity entity)
    {
        if (entity is IImmutableSnapshotEntity)
        {
            throw new InvalidOperationException(
                "Immutable snapshots cannot be updated.");
        }

        entity.UpdatedAt = DateTime.UtcNow;

        _entities.Update(entity);
    }

    public void Delete(TEntity entity)
    {
        var now = DateTime.UtcNow;

        entity.IsDeleted = true;
        entity.DeletedAt = now;
        entity.UpdatedAt = now;

        _entities.Update(entity);
    }
}
