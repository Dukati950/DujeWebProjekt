namespace Application.DTOs;

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    int ProjectId,
    string? ProjectName,
    int StatusId,
    string? StatusName,
    int PriorityId,
    string? PriorityName,
    DateTime? DueDate,
    DateTime CreatedAt);

public record TaskDetailResponse(
    int Id,
    string Title,
    string? Description,
    int ProjectId,
    string? ProjectName,
    int StatusId,
    string? StatusName,
    int PriorityId,
    string? PriorityName,
    DateTime? DueDate,
    DateTime CreatedAt,
    IReadOnlyList<TaskAssignmentResponse> Assignments,
    IReadOnlyList<CommentResponse> Comments);

public record CreateTaskRequest(
    string Title,
    string? Description,
    int ProjectId,
    int StatusId,
    int PriorityId,
    DateTime? DueDate);

public record UpdateTaskRequest(
    string Title,
    string? Description,
    int StatusId,
    int PriorityId,
    DateTime? DueDate);

public record ChangeTaskStatusRequest(int StatusId);

public record TaskAssignmentResponse(
    int UserId,
    string? Username,
    int TaskItemId,
    DateTime AssignedAt);

public record AssignUserRequest(int UserId);
