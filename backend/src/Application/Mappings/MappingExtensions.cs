using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class MappingExtensions
{
    public static UserResponse ToResponse(this User user) =>
        new(
            user.Id,
            user.Username,
            user.Email,
            user.RoleId,
            user.Role?.Name,
            user.CreatedAt);

    public static ProjectResponse ToResponse(this Project project) =>
        new(
            project.Id,
            project.Name,
            project.Description,
            project.OwnerId,
            project.Owner?.Username,
            project.CreatedAt,
            project.Deadline);

    public static ProjectDetailResponse ToDetailResponse(this Project project) =>
        new(
            project.Id,
            project.Name,
            project.Description,
            project.OwnerId,
            project.Owner?.Username,
            project.CreatedAt,
            project.Deadline,
            project.Tasks.Select(t => t.ToResponse()).ToList());

    public static Project ToEntity(this CreateProjectRequest request, int ownerId) =>
        new()
        {
            Name = request.Name,
            Description = request.Description,
            OwnerId = ownerId,
            Deadline = request.Deadline
        };

    public static void ApplyTo(this UpdateProjectRequest request, Project project)
    {
        project.Name = request.Name;
        project.Description = request.Description;
        project.Deadline = request.Deadline;
    }

    public static TaskResponse ToResponse(this TaskItem task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.ProjectId,
            task.Project?.Name,
            task.StatusId,
            task.Status?.Name,
            task.PriorityId,
            task.Priority?.Name,
            task.DueDate,
            task.CreatedAt);

    public static TaskDetailResponse ToDetailResponse(this TaskItem task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.ProjectId,
            task.Project?.Name,
            task.StatusId,
            task.Status?.Name,
            task.PriorityId,
            task.Priority?.Name,
            task.DueDate,
            task.CreatedAt,
            task.Assignments.Select(a => a.ToResponse()).ToList(),
            task.Comments.Select(c => c.ToResponse()).ToList());

    public static TaskItem ToEntity(this CreateTaskRequest request) =>
        new()
        {
            Title = request.Title,
            Description = request.Description,
            ProjectId = request.ProjectId,
            StatusId = request.StatusId,
            PriorityId = request.PriorityId,
            DueDate = request.DueDate
        };

    public static void ApplyTo(this UpdateTaskRequest request, TaskItem task)
    {
        task.Title = request.Title;
        task.Description = request.Description;
        task.StatusId = request.StatusId;
        task.PriorityId = request.PriorityId;
        task.DueDate = request.DueDate;
    }

    public static TaskAssignmentResponse ToResponse(this TaskAssignment assignment) =>
        new(
            assignment.UserId,
            assignment.User?.Username,
            assignment.TaskItemId,
            assignment.AssignedAt);

    public static CommentResponse ToResponse(this Comment comment) =>
        new(
            comment.Id,
            comment.Content,
            comment.TaskItemId,
            comment.UserId,
            comment.User?.Username,
            comment.CreatedAt);

    public static Comment ToEntity(this CreateCommentRequest request, int authorId) =>
        new()
        {
            Content = request.Content,
            TaskItemId = request.TaskItemId,
            UserId = authorId
        };
}
