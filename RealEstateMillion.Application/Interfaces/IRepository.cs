using MongoDB.Driver;
using System.Linq.Expressions;

public interface IRepository<T>
{
    Task<IReadOnlyCollection<T>> GetAllAsync();
    Task<IReadOnlyCollection<T>> GetAllAsync(Expression<Func<T, bool>> filter);
    Task<IReadOnlyCollection<T>> GetAllAsync(FilterDefinition<T> filter); 
    Task<T?> GetAsync(Guid id);
    Task<T?> GetAsync(Expression<Func<T, bool>> filter);
    Task CreateAsync(T entity);
    Task UpdateAsync(T entity);
    Task RemoveAsync(Guid id);
}
