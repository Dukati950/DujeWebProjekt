namespace Application.DTOs;

public record RegisterRequest(string Username, string Email, string Password);

public record LoginRequest(string UsernameOrEmail, string Password);

public record LoginResponse(string Token, DateTime ExpiresAt, UserResponse User);
