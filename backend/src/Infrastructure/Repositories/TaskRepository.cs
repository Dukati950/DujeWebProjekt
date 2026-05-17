using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context) { }

    public Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        => DbSet
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Project)
            .Include(t => t.Assignments).ThenInclude(a => a.User)
            .Include(t => t.Comments).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<TaskItem?> GetByIdForAuthorizationAsync(int id, CancellationToken cancellationToken = default)
        => DbSet
            .Include(t => t.Project)
            .Include(t => t.Assignments)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TaskItem>> ListByProjectAsync(int projectId, CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Where(t => t.ProjectId == projectId)
            .Include(t => t.Project)
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .ToListAsync(cancellationToken);
}
