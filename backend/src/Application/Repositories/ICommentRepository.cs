using Domain.Entities;

namespace Application.Repositories;

public interface ICommentRepository : IRepository<Comment>
{
    Task<IReadOnlyList<Comment>> ListByTaskAsync(int taskItemId, CancellationToken cancellationToken = default);
}
