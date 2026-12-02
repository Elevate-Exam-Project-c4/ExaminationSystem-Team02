using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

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

    public IQueryable<TEntity> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _entities;
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
       await _entities.AddAsync(entity, cancellationToken);

    public void Update(TEntity entity)
    {
        _entities.Update(entity);
    }
    public void Delete(TEntity entity)
    {
        _entities.Update(entity);
    }
    
}
