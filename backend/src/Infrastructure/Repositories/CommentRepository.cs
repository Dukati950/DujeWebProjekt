using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CommentRepository : Repository<Comment>, ICommentRepository
{
    public CommentRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Comment>> ListByTaskAsync(int taskItemId, CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Where(c => c.TaskItemId == taskItemId)
            .Include(c => c.User)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
}
