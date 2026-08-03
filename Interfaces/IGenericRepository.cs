using System.Linq.Expressions;

namespace StokTakibi.API.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task<List<T>> FindAsync(Expression<Func<T, bool>> expression);

    Task AddAsync(T entity);

    Task UpdateAsync(T entity);

    Task DeleteAsync(T entity);

    Task SaveAsync();
}