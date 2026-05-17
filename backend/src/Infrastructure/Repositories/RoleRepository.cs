using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(AppDbContext context) : base(context) { }

    public Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
}
