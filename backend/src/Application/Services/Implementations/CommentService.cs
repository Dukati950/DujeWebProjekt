using Application.Auth;
using Application.DTOs;
using Application.Exceptions;
using Application.Mappings;
using Application.Repositories;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Application.Services.Implementations;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _comments;
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;

    public CommentService(
        ICommentRepository comments,
        ITaskRepository tasks,
        ICurrentUser currentUser)
    {
        _comments = comments;
        _tasks = tasks;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<CommentResponse>> ListByTaskAsync(int taskItemId, CancellationToken cancellationToken = default)
    {
        var comments = await _comments.ListByTaskAsync(taskItemId, cancellationToken);
        return comments.Select(c => c.ToResponse()).ToList();
    }

    public async Task<CommentResponse> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.RequireUserId();

        var task = await _tasks.GetByIdForAuthorizationAsync(request.TaskItemId, cancellationToken)
            ?? throw new NotFoundException($"TaskItem {request.TaskItemId} not found.");

        if (!_currentUser.IsAdmin
            && task.Project.OwnerId != userId
            && !task.Assignments.Any(a => a.UserId == userId))
        {
            throw new ForbiddenException("Only the project owner, an assignee, or an admin may comment on this task.");
        }

        var comment = request.ToEntity(userId);
        comment.CreatedAt = DateTime.UtcNow;

        await _comments.AddAsync(comment, cancellationToken);
        await _comments.SaveChangesAsync(cancellationToken);

        return comment.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.RequireUserId();

        var comment = await _comments.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Comment {id} not found.");

        if (!_currentUser.IsAdmin && comment.UserId != userId)
            throw new ForbiddenException("Only the comment author or an admin may delete this comment.");

        _comments.Remove(comment);
        await _comments.SaveChangesAsync(cancellationToken);
    }
}
