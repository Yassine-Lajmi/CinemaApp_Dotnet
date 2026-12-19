
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace TP2_EFCore.Repositories;

public interface IGenericRepository<T, TContext>
    where T : class
    where TContext : DbContext
{
    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(object id);

    Task<List<T>> FindAsync(
        Expression<Func<T, bool>> predicate);

    IQueryable<T> Query();

    Task AddAsync(T entity);

    void Update(T entity);

    void Remove(T entity);

    Task<int> SaveChangesAsync();
}
