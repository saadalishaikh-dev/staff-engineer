namespace TaskManager.API.Repositories;

/// <summary>
/// Generic repository interface - Interview topic: Repository pattern benefits
/// Pros: Abstracts data layer, easier testing/mocking, centralized query logic
/// Cons: Can become "generic over-engineering" if queries are too varied
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
