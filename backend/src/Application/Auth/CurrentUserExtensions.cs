using Application.Exceptions;

namespace Application.Auth;

public static class CurrentUserExtensions
{
    public static int RequireUserId(this ICurrentUser user) =>
        user.IsAuthenticated && user.UserId is int id
            ? id
            : throw new UnauthorizedException("Authentication is required.");

    public static void EnsureOwnerOrAdmin(this ICurrentUser user, int ownerId, string forbiddenMessage)
    {
        var userId = user.RequireUserId();
        if (user.IsAdmin || userId == ownerId) return;
        throw new ForbiddenException(forbiddenMessage);
    }
}
