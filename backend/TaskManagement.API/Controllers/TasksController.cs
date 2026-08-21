using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs.Common;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger      = logger;
    }

    /// <summary>Get paginated filtered task list.</summary>
    [HttpGet]
    public async Task<IActionResult> GetTasks([FromQuery] TaskFilterDto filter)
    {
        var (userId, isAdmin) = GetUserContext();
        var result = await _taskService.GetTasksAsync(filter, userId, isAdmin);
        return Ok(ApiResponse<PagedResult<TaskDto>>.Ok(result));
    }

    /// <summary>Get a single task by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var (userId, isAdmin) = GetUserContext();
        var task = await _taskService.GetTaskByIdAsync(id, userId, isAdmin);
        if (task == null)
            return NotFound(ApiResponse<object>.Fail($"Task {id} not found."));
        return Ok(ApiResponse<TaskDto>.Ok(task));
    }

    /// <summary>Create a new task.</summary>
    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var (userId, _) = GetUserContext();
        var task = await _taskService.CreateTaskAsync(dto, userId);
        return CreatedAtAction(nameof(GetTask), new { id = task.Id },
            ApiResponse<TaskDto>.Ok(task, "Task created successfully."));
    }

    /// <summary>Update an existing task.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var (userId, isAdmin) = GetUserContext();
        var task = await _taskService.UpdateTaskAsync(id, dto, userId, isAdmin);
        return Ok(ApiResponse<TaskDto>.Ok(task, "Task updated successfully."));
    }

    /// <summary>Soft-delete a task.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var (userId, isAdmin) = GetUserContext();
        await _taskService.DeleteTaskAsync(id, userId, isAdmin);
        return Ok(ApiResponse<object>.Ok(null!, "Task deleted successfully."));
    }

    private (string userId, bool isAdmin) GetUserContext()
    {
        var userId  = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var isAdmin = User.IsInRole(UserRole.Admin);
        return (userId, isAdmin);
    }
}
