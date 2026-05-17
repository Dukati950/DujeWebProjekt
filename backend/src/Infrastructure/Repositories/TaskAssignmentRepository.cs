using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TaskAssignmentRepository : Repository<TaskAssignment>, ITaskAssignmentRepository
{
    public TaskAssignmentRepository(AppDbContext context) : base(context) { }

    public Task<TaskAssignment?> GetAsync(int userId, int taskItemId, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(a => a.UserId == userId && a.TaskItemId == taskItemId, cancellationToken);

    public Task<bool> ExistsAsync(int userId, int taskItemId, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(a => a.UserId == userId && a.TaskItemId == taskItemId, cancellationToken);
}
