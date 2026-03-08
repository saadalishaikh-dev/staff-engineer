using TaskManager.API.Models;

namespace TaskManager.API.Repositories;

/// <summary>
/// Specific repository interface for TaskItem.
/// Extends generic repo with domain-specific queries.
/// Interview topic: When to use specific vs generic repositories
/// </summary>
public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId);
    Task<IEnumerable<TaskItem>> GetByStatusAsync(int userId, Models.TaskStatus status);
    Task<IEnumerable<TaskItem>> GetByPriorityAsync(int userId, TaskPriority priority);
    Task<IEnumerable<TaskItem>> GetOverdueTasksAsync(int userId);
    Task<int> GetTaskCountByUserAsync(int userId);
}
