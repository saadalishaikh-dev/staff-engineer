using AutoMapper;
using TaskManager.API.DTOs;
using TaskManager.API.Models;
using TaskManager.API.Repositories;

namespace TaskManager.API.Services;

/// <summary>
/// Task service implementation.
/// Interview topics:
/// - async/await: non-blocking I/O, frees thread pool threads.
/// - AutoMapper: reduces manual property mapping boilerplate.
/// - Service layer: business rules (e.g., ownership checks) live here, not in controllers.
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public TaskService(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TaskItemDto>> GetUserTasksAsync(int userId)
    {
        var tasks = await _taskRepository.GetByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<TaskItemDto>>(tasks);
    }

    public async Task<TaskItemDto?> GetTaskByIdAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        // Ownership check: users can only access their own tasks
        if (task is null || task.UserId != userId)
            return null;

        return _mapper.Map<TaskItemDto>(task);
    }

    public async Task<TaskItemDto> CreateTaskAsync(CreateTaskDto dto, int userId)
    {
        var task = _mapper.Map<TaskItem>(dto);
        task.UserId = userId;

        var created = await _taskRepository.AddAsync(task);
        return _mapper.Map<TaskItemDto>(created);
    }

    public async Task<TaskItemDto?> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId)
    {
        var existing = await _taskRepository.GetByIdAsync(id);

        if (existing is null || existing.UserId != userId)
            return null;

        _mapper.Map(dto, existing);
        existing.UpdatedAt = DateTime.UtcNow;

        await _taskRepository.UpdateAsync(existing);
        return _mapper.Map<TaskItemDto>(existing);
    }

    public async Task<bool> DeleteTaskAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task is null || task.UserId != userId)
            return false;

        await _taskRepository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<TaskItemDto>> GetOverdueTasksAsync(int userId)
    {
        var tasks = await _taskRepository.GetOverdueTasksAsync(userId);
        return _mapper.Map<IEnumerable<TaskItemDto>>(tasks);
    }

    public async Task<IEnumerable<TaskItemDto>> GetTasksByStatusAsync(int userId, string status)
    {
        if (!Enum.TryParse<Models.TaskStatus>(status, true, out var taskStatus))
            return Enumerable.Empty<TaskItemDto>();

        var tasks = await _taskRepository.GetByStatusAsync(userId, taskStatus);
        return _mapper.Map<IEnumerable<TaskItemDto>>(tasks);
    }
}
