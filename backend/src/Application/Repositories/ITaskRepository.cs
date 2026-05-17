using Domain.Entities;

namespace Application.Repositories;

public interface ITaskRepository : IRepository<TaskItem>
{
    Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskItem?> GetByIdForAuthorizationAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskItem>> ListByProjectAsync(int projectId, CancellationToken cancellationToken = default);
}
