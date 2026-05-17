using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context) { }

    public override async Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Include(p => p.Owner)
            .ToListAsync(cancellationToken);

    public Task<Project?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default)
        => DbSet
            .Include(p => p.Owner)
            .Include(p => p.Tasks).ThenInclude(t => t.Priority)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
}
