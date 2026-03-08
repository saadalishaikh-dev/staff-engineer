using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.API.Helpers;
using TaskManager.API.Services;

namespace TaskManager.API.Controllers;

/// <summary>
/// Tasks API controller.
/// Interview topics:
/// - [Authorize]: Requires valid JWT. The middleware validates before the action runs.
/// - ActionResult vs IActionResult: ActionResult<T> gives type safety + HTTP semantics.
/// - Route params vs query strings: route for identity (id), query for filtering (status).
/// - Model validation: [ApiController] auto-returns 400 if ModelState is invalid.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>GET /api/tasks - Get all tasks for the authenticated user</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetTasks(
        [FromQuery] string? status = null)
    {
        var userId = ClaimsHelper.GetUserId(User);

        var tasks = status is not null
            ? await _taskService.GetTasksByStatusAsync(userId, status)
            : await _taskService.GetUserTasksAsync(userId);

        return Ok(tasks);
    }

    /// <summary>GET /api/tasks/{id} - Get a specific task</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItemDto>> GetTask(int id)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var task = await _taskService.GetTaskByIdAsync(id, userId);

        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>GET /api/tasks/overdue - Get overdue tasks</summary>
    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetOverdueTasks()
    {
        var userId = ClaimsHelper.GetUserId(User);
        var tasks = await _taskService.GetOverdueTasksAsync(userId);
        return Ok(tasks);
    }

    /// <summary>POST /api/tasks - Create a new task</summary>
    [HttpPost]
    public async Task<ActionResult<TaskItemDto>> CreateTask([FromBody] CreateTaskDto dto)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var task = await _taskService.CreateTaskAsync(dto, userId);

        // Returns 201 Created with Location header
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    /// <summary>PUT /api/tasks/{id} - Update a task</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskItemDto>> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var task = await _taskService.UpdateTaskAsync(id, dto, userId);

        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>DELETE /api/tasks/{id} - Delete a task</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var deleted = await _taskService.DeleteTaskAsync(id, userId);

        return deleted ? NoContent() : NotFound();
    }
}
