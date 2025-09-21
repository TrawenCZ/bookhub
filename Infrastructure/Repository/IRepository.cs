using DataAccessLayer.Entities;

namespace Infrastructure.Repository;

public interface IRepository<T>
    where T : BaseEntity
{
    void Add(T entity);
    void Delete(T entity);
    void MarkAsDeleted(T entity);
    void Update(T entity);
    Task<T?> GetByIdAsync(int id);
    public IQueryable<T> GetQueryable();
    public IQueryable<T> GetQueryableAsNoTracking();
    Task<bool> ExistsByIdAsync(int id);
    void SaveChanges();
}
