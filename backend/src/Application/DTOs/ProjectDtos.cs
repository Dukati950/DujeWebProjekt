namespace Application.DTOs;

public record ProjectResponse(
    int Id,
    string Name,
    string? Description,
    int OwnerId,
    string? OwnerUsername,
    DateTime CreatedAt,
    DateTime? Deadline);

public record ProjectDetailResponse(
    int Id,
    string Name,
    string? Description,
    int OwnerId,
    string? OwnerUsername,
    DateTime CreatedAt,
    DateTime? Deadline,
    IReadOnlyList<TaskResponse> Tasks);

public record CreateProjectRequest(
    string Name,
    string? Description,
    DateTime? Deadline);

public record UpdateProjectRequest(
    string Name,
    string? Description,
    DateTime? Deadline);
