using System.Linq.Expressions;

namespace Internet_1.Repositories.Abstract;

/// <summary>
/// Tüm tablolar için ortak (generic) veri erişim sözleşmesi.
/// </summary>
public interface IRepository<T> where T : class
{
    IQueryable<T> Query();

    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null,
                              params Expression<Func<T, object>>[] includes);

    Task<T?> GetByIdAsync(int id);

    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filter,
                                 params Expression<Func<T, object>>[] includes);

    Task<bool> AnyAsync(Expression<Func<T, bool>> filter);

    Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);

    Task<int> SaveAsync();
}
