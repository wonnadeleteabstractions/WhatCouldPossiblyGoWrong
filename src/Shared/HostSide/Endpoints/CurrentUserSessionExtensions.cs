using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

/// <summary>
///     Extensions for reading the current user in endpoint handlers.
/// </summary>
public static class CurrentUserSessionExtensions
{
    /// <summary>
    ///     Returns the identifier of the authenticated user.
    /// </summary>
    public static Guid GetRequiredUserId(this ICurrentUserSession currentUserSession)
    {
        ArgumentNullException.ThrowIfNull(currentUserSession);

        return currentUserSession.UserId ?? throw new UnauthorizedException();
    }

    /// <summary>
    ///     Returns whether the current user has the role.
    /// </summary>
    public static bool HasRole(this ICurrentUserSession currentUserSession, UserRole role)
    {
        ArgumentNullException.ThrowIfNull(currentUserSession);

        return currentUserSession.Roles?.Contains(role) ?? false;
    }
}