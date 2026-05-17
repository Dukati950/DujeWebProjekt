using Application.Auth;
using Application.DTOs;
using Application.Exceptions;
using Application.Mappings;
using Application.Repositories;
using Application.Services.Interfaces;

namespace Application.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly ICurrentUser _currentUser;

    public UserService(
        IUserRepository users,
        IRoleRepository roles,
        ICurrentUser currentUser)
    {
        _users = users;
        _roles = roles;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<UserResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var users = await _users.ListWithRolesAsync(cancellationToken);
        return users.Select(u => u.ToResponse()).ToList();
    }

    public async Task<IReadOnlyList<UserResponse>> ListAssignableAsync(CancellationToken cancellationToken = default)
    {
        var users = await _users.ListAssignableAsync(cancellationToken);
        return users.Select(u => u.ToResponse()).ToList();
    }

    public async Task<UserResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdWithRoleAsync(id, cancellationToken);
        return user?.ToResponse();
    }

    public async Task<UserResponse> UpdateRoleAsync(int id, UpdateUserRoleRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdWithRoleAsync(id, cancellationToken)
            ?? throw new NotFoundException($"User {id} not found.");

        if (_currentUser.UserId == id)
            throw new ConflictException("Admins cannot change their own role.");

        var role = await _roles.GetByIdAsync(request.RoleId, cancellationToken)
            ?? throw new NotFoundException($"Role {request.RoleId} not found.");

        if (user.RoleId == role.Id)
            return user.ToResponse();

        user.RoleId = role.Id;
        user.Role = role;
        _users.Update(user);
        await _users.SaveChangesAsync(cancellationToken);

        return user.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"User {id} not found.");

        if (_currentUser.UserId == id)
            throw new ConflictException("Admins cannot delete their own account.");

        _users.Remove(user);
        await _users.SaveChangesAsync(cancellationToken);
    }
}
