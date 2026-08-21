using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs.Common;
using TaskManagement.Core.DTOs.Dashboard;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly ITaskService _taskService;

    public DashboardController(ITaskService taskService) =>
        _taskService = taskService;

    /// <summary>Task counts by status. Admins see all; users see their own.</summary>
    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var userId  = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var isAdmin = User.IsInRole(UserRole.Admin);
        var stats   = await _taskService.GetDashboardAsync(userId, isAdmin);
        return Ok(ApiResponse<DashboardDto>.Ok(stats));
    }
}
