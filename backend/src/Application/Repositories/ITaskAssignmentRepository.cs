using Domain.Entities;

namespace Application.Repositories;

public interface ITaskAssignmentRepository
{
    Task<TaskAssignment?> GetAsync(int userId, int taskItemId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int userId, int taskItemId, CancellationToken cancellationToken = default);
    Task<TaskAssignment> AddAsync(TaskAssignment assignment, CancellationToken cancellationToken = default);
    void Remove(TaskAssignment assignment);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
