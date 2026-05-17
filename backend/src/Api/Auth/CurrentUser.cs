using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Auth;

namespace Api.Auth;

public class CurrentUser : ICurrentUser
{
    public const string AdminRole = "Admin";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public int? UserId
    {
        get
        {
            var raw = Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return int.TryParse(raw, out var id) ? id : null;
        }
    }

    public string? Role => Principal?.FindFirstValue("role");

    public bool IsAdmin => string.Equals(Role, AdminRole, StringComparison.Ordinal);
}
