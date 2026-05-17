using Domain.Entities;

namespace Application.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> GetByIdWithRoleAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> ListWithRolesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> ListAssignableAsync(CancellationToken cancellationToken = default);
}
