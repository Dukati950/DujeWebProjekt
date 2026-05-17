using Application.DTOs;

namespace Application.Services.Interfaces;

public interface ITaskService
{
    Task<TaskDetailResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskResponse>> ListByProjectAsync(int projectId, CancellationToken cancellationToken = default);
    Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
    Task<TaskResponse> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default);
    Task<TaskResponse> ChangeStatusAsync(int id, int statusId, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<TaskAssignmentResponse> AssignUserAsync(int taskId, int userId, CancellationToken cancellationToken = default);
    Task UnassignUserAsync(int taskId, int userId, CancellationToken cancellationToken = default);
}
