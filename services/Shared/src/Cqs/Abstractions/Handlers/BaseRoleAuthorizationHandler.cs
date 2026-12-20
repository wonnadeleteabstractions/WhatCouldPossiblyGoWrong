using MediatR;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

/// <summary>
///     Base authorization handler that restricts a request to users holding at least one of
///     <see cref="AllowedRoles"/>.
/// </summary>
/// <typeparam name="TRequest">Type of request.</typeparam>
public abstract class BaseRoleAuthorizationHandler<TRequest>(
    ICurrentUserSession currentUser)
    : IAuthorizationHandler<TRequest>
    where TRequest : IBaseRequest
{
    /// <summary>The current authenticated user's session context.</summary>
    protected ICurrentUserSession CurrentUser { get; } = currentUser;

    /// <summary>Roles allowed to process the request; the user needs any one of them.</summary>
    protected abstract IReadOnlyCollection<UserRole> AllowedRoles { get; }

    /// <inheritdoc/>
    public virtual Task AuthorizeAsync(TRequest request, CancellationToken cancellationToken)
    {
        RequireAnyRole(AllowedRoles);
        return Task.CompletedTask;
    }

    /// <summary>
    ///     Throws <see cref="ForbiddenException"/> unless the current user holds any of <paramref name="allowedRoles"/>.
    /// </summary>
    protected void RequireAnyRole(IReadOnlyCollection<UserRole> allowedRoles)
    {
        ArgumentNullException.ThrowIfNull(allowedRoles);

        var userRoles = CurrentUser.Roles;

        if (userRoles is not null && userRoles.Any(allowedRoles.Contains))
        {
            return;
        }

        throw new ForbiddenException(BuildAccessDeniedMessage(allowedRoles));
    }

    /// <summary>
    ///     Builds a human-readable access denied message.
    /// </summary>
    private static string BuildAccessDeniedMessage(IEnumerable<UserRole> allowedRoles)
    {
        var roles = string.Join(", ", allowedRoles.Select(r => r.ToDefinition().ToString()));
        return $"Access denied for operation '{typeof(TRequest).Name}'. Required roles: {roles}.";
    }
}