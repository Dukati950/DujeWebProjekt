using Domain.Entities;

namespace Application.Auth;

public interface IJwtTokenService
{
    TokenResult GenerateToken(User user);
}

public record TokenResult(string Token, DateTime ExpiresAt);
