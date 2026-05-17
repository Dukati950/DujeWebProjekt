using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _tasks;

    public TasksController(ITaskService tasks)
    {
        _tasks = tasks;
    }

    [HttpGet("api/projects/{projectId:int}/tasks")]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> ListByProject(int projectId, CancellationToken cancellationToken)
    {
        var tasks = await _tasks.ListByProjectAsync(projectId, cancellationToken);
        return Ok(tasks);
    }

    [HttpGet("api/tasks/{id:int}")]
    public async Task<ActionResult<TaskDetailResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(id, cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost("api/projects/{projectId:int}/tasks")]
    public async Task<ActionResult<TaskResponse>> Create(int projectId, [FromBody] CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var scoped = request with { ProjectId = projectId };
        var created = await _tasks.CreateAsync(scoped, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("api/tasks/{id:int}")]
    public async Task<ActionResult<TaskResponse>> Update(int id, [FromBody] UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        var updated = await _tasks.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpPatch("api/tasks/{id:int}/status")]
    public async Task<ActionResult<TaskResponse>> ChangeStatus(int id, [FromBody] ChangeTaskStatusRequest request, CancellationToken cancellationToken)
    {
        var updated = await _tasks.ChangeStatusAsync(id, request.StatusId, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("api/tasks/{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _tasks.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("api/tasks/{id:int}/assign")]
    public async Task<ActionResult<TaskAssignmentResponse>> Assign(int id, [FromBody] AssignUserRequest request, CancellationToken cancellationToken)
    {
        var assignment = await _tasks.AssignUserAsync(id, request.UserId, cancellationToken);
        return Ok(assignment);
    }

    [HttpDelete("api/tasks/{id:int}/assign/{userId:int}")]
    public async Task<IActionResult> Unassign(int id, int userId, CancellationToken cancellationToken)
    {
        await _tasks.UnassignUserAsync(id, userId, cancellationToken);
        return NoContent();
    }
}
