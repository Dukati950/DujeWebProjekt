using Application.Auth;
using Application.DTOs;
using Application.Exceptions;
using Application.Mappings;
using Application.Repositories;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Application.Services.Implementations;

public class AuthService : IAuthService
{
    private const string DefaultRoleName = "User";

    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUserRepository users,
        IRoleRepository roles,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _users = users;
        _roles = roles;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username))
            throw new ValidationException("Username is required.");
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("Email is required.");
        if (password.Length < 8)
            throw new ValidationException("Password must be at least 8 characters.");

        if (await _users.UsernameExistsAsync(username, cancellationToken))
            throw new ConflictException($"Username '{username}' is already taken.");
        if (await _users.EmailExistsAsync(email, cancellationToken))
            throw new ConflictException($"Email '{email}' is already registered.");

        var role = await _roles.GetByNameAsync(DefaultRoleName, cancellationToken)
            ?? throw new InvalidOperationException($"Default role '{DefaultRoleName}' is not seeded.");

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = _passwordHasher.Hash(password),
            RoleId = role.Id,
            CreatedAt = DateTime.UtcNow
        };

        await _users.AddAsync(user, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        user.Role = role;
        return user.ToResponse();
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var identifier = request.UsernameOrEmail?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
            throw new UnauthorizedException("Invalid credentials.");

        var user = await _users.GetByUsernameAsync(identifier, cancellationToken)
            ?? await _users.GetByEmailAsync(identifier.ToLowerInvariant(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash))
            throw new UnauthorizedException("Invalid credentials.");

        var token = _jwtTokenService.GenerateToken(user);
        return new LoginResponse(token.Token, token.ExpiresAt, user.ToResponse());
    }
}
