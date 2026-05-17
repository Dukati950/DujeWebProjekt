using Domain.Entities;

namespace Application.Repositories;

public interface IProjectRepository : IRepository<Project>
{
    Task<Project?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default);
}
