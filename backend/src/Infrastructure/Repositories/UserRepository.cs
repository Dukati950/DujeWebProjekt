using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => DbSet
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
        => DbSet
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(u => u.Email == email, cancellationToken);

    public Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(u => u.Username == username, cancellationToken);

    public Task<User?> GetByIdWithRoleAsync(int id, CancellationToken cancellationToken = default)
        => DbSet
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<IReadOnlyList<User>> ListWithRolesAsync(CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Include(u => u.Role)
            .OrderBy(u => u.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> ListAssignableAsync(CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => u.Role!.Name != "Admin")
            .OrderBy(u => u.Username)
            .ToListAsync(cancellationToken);
}
