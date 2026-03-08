using Microsoft.EntityFrameworkCore;
using TaskManager.API.Data;
using TaskManager.API.Models;

namespace TaskManager.API.Repositories;

/// <summary>
/// Concrete task repository with EF Core LINQ queries.
/// Interview topics: LINQ, Include (eager loading), AsNoTracking for read-only queries.
/// </summary>
public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context) { }

    // Override to include navigation properties (eager loading)
    public override async Task<TaskItem?> GetByIdAsync(int id)
        => await _context.Tasks
            .Include(t => t.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId)
        => await _context.Tasks
            .Where(t => t.UserId == userId)
            .Include(t => t.Category)
            .OrderByDescending(t => t.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetByStatusAsync(int userId, Models.TaskStatus status)
        => await _context.Tasks
            .Where(t => t.UserId == userId && t.Status == status)
            .Include(t => t.Category)
            .OrderBy(t => t.DueDate)
            .AsNoTracking()
            .ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetByPriorityAsync(int userId, TaskPriority priority)
        => await _context.Tasks
            .Where(t => t.UserId == userId && t.Priority == priority)
            .Include(t => t.Category)
            .OrderBy(t => t.DueDate)
            .AsNoTracking()
            .ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetOverdueTasksAsync(int userId)
    {
        var now = DateTime.UtcNow;
        return await _context.Tasks
            .Where(t => t.UserId == userId
                     && t.DueDate.HasValue
                     && t.DueDate.Value < now
                     && t.Status != Models.TaskStatus.Done)
            .Include(t => t.Category)
            .OrderBy(t => t.DueDate)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<int> GetTaskCountByUserAsync(int userId)
        => await _context.Tasks.CountAsync(t => t.UserId == userId);
}
