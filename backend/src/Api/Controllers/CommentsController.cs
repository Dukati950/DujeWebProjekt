using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _comments;

    public CommentsController(ICommentService comments)
    {
        _comments = comments;
    }

    [HttpGet("api/tasks/{taskId:int}/comments")]
    public async Task<ActionResult<IReadOnlyList<CommentResponse>>> ListByTask(int taskId, CancellationToken cancellationToken)
    {
        var comments = await _comments.ListByTaskAsync(taskId, cancellationToken);
        return Ok(comments);
    }

    [HttpPost("api/tasks/{taskId:int}/comments")]
    public async Task<ActionResult<CommentResponse>> Create(int taskId, [FromBody] CreateCommentRequest request, CancellationToken cancellationToken)
    {
        var scoped = request with { TaskItemId = taskId };
        var created = await _comments.CreateAsync(scoped, cancellationToken);
        return Ok(created);
    }

    [HttpDelete("api/comments/{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _comments.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
