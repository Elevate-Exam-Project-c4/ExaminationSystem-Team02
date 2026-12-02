using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;

namespace exam_system.Persistence.DataAccess;

public sealed class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    private readonly DbSet<TEntity> _entities;

    public GenericRepository(AppDbContext dbContext)
    {
        _entities = dbContext.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await GetByIdAsync(new object[] { id },cancellationToken);
    }

    public async Task<TEntity?> GetByIdAsync(object[] keyValues, CancellationToken cancellationToken = default)
    {
        var entity = await _entities.FindAsync(keyValues, cancellationToken);

        return entity;
    }

    public IQueryable<TEntity> GetAllAsync(bool withNoTracking = true, CancellationToken cancellationToken = default)
    {
        var query = _entities.AsQueryable();
        if (withNoTracking)
            query = query.AsNoTracking();

        return query;
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        entity.CreatedAt = now;
        entity.UpdatedAt = now;

        await _entities.AddAsync(entity,cancellationToken);
    }

    public void Update(TEntity entity)
    {
        if (entity is ImmutableSnapshotEntity)
        {
            throw new InvalidOperationException(
                "Immutable snapshots cannot be updated.");
        }
        entity.UpdatedAt = DateTime.UtcNow;
        _entities.Update(entity);
    }
    public void Delete(TEntity entity)
    {
        if (entity is not SoftDeletableEntity softDeletable)
        {
            throw new InvalidOperationException(
                "This entity does not support soft deletion.");
        }

        var now = DateTime.UtcNow;

        softDeletable.IsDeleted = true;
        softDeletable.DeletedAt = now;
        softDeletable.UpdatedAt = now;

        _entities.Update(entity);
    }
    public async Task<TEntity?> GetByIdAsync(object[] keyValues,CancellationToken cancellationToken = default)
    {
        var entity = await _entities.FindAsync(keyValues,cancellationToken);

        if (entity is SoftDeletableEntity
            {
                IsDeleted: true
            })
        {
            return null;
        }

        return entity;
    }
    public async Task AddRangeAsync(IEnumerable<TEntity> entities,CancellationToken cancellationToken = default)
    {
        var items = entities.ToList();

        var now = DateTime.UtcNow;

        foreach (var entity in items)
        {
            entity.CreatedAt = now;
            entity.UpdatedAt = now;
        }

        await _entities.AddRangeAsync(items,cancellationToken);
    }
}
