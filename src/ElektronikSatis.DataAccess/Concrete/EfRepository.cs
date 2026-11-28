using System.Linq.Expressions;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.DataAccess.Context;
using ElektronikSatis.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.DataAccess.Concrete;

public class EfRepository<T>(ElektronikDbContext context) : IRepository<T> where T : class, IEntity
{
    private readonly DbSet<T> _set = context.Set<T>();

    public IQueryable<T> Query(bool takip = false) => takip ? _set : _set.AsNoTracking();

    public Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _set.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filtre, CancellationToken ct = default) =>
        _set.FirstOrDefaultAsync(filtre, ct);

    public Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filtre = null, CancellationToken ct = default) =>
        (filtre is null ? _set.AsNoTracking() : _set.AsNoTracking().Where(filtre)).ToListAsync(ct);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> filtre, CancellationToken ct = default) =>
        _set.AnyAsync(filtre, ct);

    public Task<int> CountAsync(Expression<Func<T, bool>>? filtre = null, CancellationToken ct = default) =>
        filtre is null ? _set.CountAsync(ct) : _set.CountAsync(filtre, ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) => await _set.AddAsync(entity, ct);

    public Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default) => _set.AddRangeAsync(entities, ct);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);
}
