using Application.Auth;
using Application.DTOs;
using Application.Exceptions;
using Application.Mappings;
using Application.Repositories;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Application.Services.Implementations;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly IProjectRepository _projects;
    private readonly ICurrentUser _currentUser;

    public TaskService(
        ITaskRepository tasks,
        ITaskAssignmentRepository assignments,
        IProjectRepository projects,
        ICurrentUser currentUser)
    {
        _tasks = tasks;
        _assignments = assignments;
        _projects = projects;
        _currentUser = currentUser;
    }

    public async Task<TaskDetailResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdWithDetailsAsync(id, cancellationToken);
        return task?.ToDetailResponse();
    }

    public async Task<IReadOnlyList<TaskResponse>> ListByProjectAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var tasks = await _tasks.ListByProjectAsync(projectId, cancellationToken);
        return tasks.Select(t => t.ToResponse()).ToList();
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        _currentUser.RequireUserId();

        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken)
            ?? throw new NotFoundException($"Project {request.ProjectId} not found.");

        _currentUser.EnsureOwnerOrAdmin(project.OwnerId, "Only the project owner or an admin may create tasks in this project.");

        request = request with { Title = ValidateTitle(request.Title) };

        var task = request.ToEntity();
        task.CreatedAt = DateTime.UtcNow;
        task.Project = project;

        await _tasks.AddAsync(task, cancellationToken);
        await _tasks.SaveChangesAsync(cancellationToken);

        return task.ToResponse();
    }

    public async Task<TaskResponse> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdForAuthorizationAsync(id, cancellationToken)
            ?? throw new NotFoundException($"TaskItem {id} not found.");

        EnsureOwnerAssigneeOrAdmin(task, "Only the project owner, an assignee, or an admin may update this task.");

        request = request with { Title = ValidateTitle(request.Title) };

        request.ApplyTo(task);
        _tasks.Update(task);
        await _tasks.SaveChangesAsync(cancellationToken);

        return task.ToResponse();
    }

    public async Task<TaskResponse> ChangeStatusAsync(int id, int statusId, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdForAuthorizationAsync(id, cancellationToken)
            ?? throw new NotFoundException($"TaskItem {id} not found.");

        EnsureAssigneeOrAdmin(task, "Only an assignee or an admin may change this task's status.");

        task.StatusId = statusId;
        _tasks.Update(task);
        await _tasks.SaveChangesAsync(cancellationToken);

        return task.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdForAuthorizationAsync(id, cancellationToken)
            ?? throw new NotFoundException($"TaskItem {id} not found.");

        _currentUser.EnsureOwnerOrAdmin(task.Project.OwnerId, "Only the project owner or an admin may delete this task.");

        _tasks.Remove(task);
        await _tasks.SaveChangesAsync(cancellationToken);
    }

    public async Task<TaskAssignmentResponse> AssignUserAsync(int taskId, int userId, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdForAuthorizationAsync(taskId, cancellationToken)
            ?? throw new NotFoundException($"TaskItem {taskId} not found.");

        _currentUser.EnsureOwnerOrAdmin(task.Project.OwnerId, "Only the project owner or an admin may assign users to this task.");

        if (await _assignments.ExistsAsync(userId, taskId, cancellationToken))
            throw new ConflictException($"User {userId} is already assigned to task {taskId}.");

        var assignment = new TaskAssignment
        {
            TaskItemId = taskId,
            UserId = userId,
            AssignedAt = DateTime.UtcNow
        };

        await _assignments.AddAsync(assignment, cancellationToken);
        await _assignments.SaveChangesAsync(cancellationToken);

        return assignment.ToResponse();
    }

    public async Task UnassignUserAsync(int taskId, int userId, CancellationToken cancellationToken = default)
    {
        var task = await _tasks.GetByIdForAuthorizationAsync(taskId, cancellationToken)
            ?? throw new NotFoundException($"TaskItem {taskId} not found.");

        _currentUser.EnsureOwnerOrAdmin(task.Project.OwnerId, "Only the project owner or an admin may remove assignments from this task.");

        var assignment = await _assignments.GetAsync(userId, taskId, cancellationToken);
        if (assignment is null) return;

        _assignments.Remove(assignment);
        await _assignments.SaveChangesAsync(cancellationToken);
    }

    private static string ValidateTitle(string? title)
    {
        var trimmed = title?.Trim() ?? string.Empty;
        if (trimmed.Length < 3 || trimmed.Length > 30)
            throw new ValidationException("Task title must be between 3 and 30 characters.");
        return trimmed;
    }

    private void EnsureOwnerAssigneeOrAdmin(TaskItem task, string forbiddenMessage)
    {
        var userId = _currentUser.RequireUserId();
        if (_currentUser.IsAdmin) return;
        if (task.Project.OwnerId == userId) return;
        if (task.Assignments.Any(a => a.UserId == userId)) return;
        throw new ForbiddenException(forbiddenMessage);
    }

    private void EnsureAssigneeOrAdmin(TaskItem task, string forbiddenMessage)
    {
        var userId = _currentUser.RequireUserId();
        if (_currentUser.IsAdmin) return;
        if (task.Assignments.Any(a => a.UserId == userId)) return;
        throw new ForbiddenException(forbiddenMessage);
    }
}
