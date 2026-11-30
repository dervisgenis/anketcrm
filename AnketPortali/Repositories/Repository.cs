using System.Linq.Expressions;
using AnketPortali.Data;
using AnketPortali.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public IQueryable<T> Query() => _dbSet.AsQueryable();

    public virtual async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null,
                                                   params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet;
        foreach (var include in includes)
            query = query.Include(include);

        if (filter != null)
            query = query.Where(filter);

        return await query.ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filter,
                                                      params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet;
        foreach (var include in includes)
            query = query.Include(include);

        return await query.FirstOrDefaultAsync(filter);
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> filter) => await _dbSet.AnyAsync(filter);

    public async Task<int> CountAsync(Expression<Func<T, bool>>? filter = null) =>
        filter == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(filter);

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T entity) => _dbSet.Update(entity);

    public void Delete(T entity) => _dbSet.Remove(entity);

    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
}
