using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class Repository<T> : IRepository<T>
    where T : BaseEntity
{
    private readonly DbSet<T> _dbSet;

    public Repository(BookHubDbContext context)
    {
        _dbSet = context.Set<T>();
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public void MarkAsDeleted(T entity)
    {
        entity.Deleted = true;
        _dbSet.Update(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        var foundEntity = await _dbSet.FindAsync(id);
        return foundEntity == null || foundEntity.Deleted ? null : foundEntity;
    }

    public IQueryable<T> GetQueryable()
    {
        return _dbSet.Where(e => !e.Deleted);
    }

    public IQueryable<T> GetQueryableAsNoTracking()
    {
        return GetQueryable().AsNoTracking();
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _dbSet.AnyAsync(b => b.Id == id && !b.Deleted);
    }

    public void SaveChanges() { }
}
