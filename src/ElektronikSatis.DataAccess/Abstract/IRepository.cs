using System.Linq.Expressions;
using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.DataAccess.Abstract;

/// <summary>
/// Generic repository sözleşmesi. <see cref="Query"/> metodu servis katmanında
/// Include / filtre / projeksiyon kurmayı sağlar.
/// </summary>
public interface IRepository<T> where T : class, IEntity
{
    IQueryable<T> Query(bool takip = false);
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filtre, CancellationToken ct = default);
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filtre = null, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> filtre, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? filtre = null, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
}
