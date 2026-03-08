using TaskManager.API.DTOs;

namespace TaskManager.API.Services;

/// <summary>
/// Task service interface.
/// Interview topic: Why a service layer between controller and repository?
/// Pros: Business logic centralized, controllers stay thin, reusable across multiple entry points.
/// </summary>
public interface ITaskService
{
    Task<IEnumerable<TaskItemDto>> GetUserTasksAsync(int userId);
    Task<TaskItemDto?> GetTaskByIdAsync(int id, int userId);
    Task<TaskItemDto> CreateTaskAsync(CreateTaskDto dto, int userId);
    Task<TaskItemDto?> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId);
    Task<bool> DeleteTaskAsync(int id, int userId);
    Task<IEnumerable<TaskItemDto>> GetOverdueTasksAsync(int userId);
    Task<IEnumerable<TaskItemDto>> GetTasksByStatusAsync(int userId, string status);
}
