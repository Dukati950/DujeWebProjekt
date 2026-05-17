namespace Application.DTOs;

public record UserResponse(
    int Id,
    string Username,
    string Email,
    int RoleId,
    string? RoleName,
    DateTime CreatedAt);

public record UpdateUserRoleRequest(int RoleId);
