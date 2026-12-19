using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Common.Utilities;

namespace WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.Authorization;

/// <summary>
///     Creates <see cref="ICurrentUserSession"/> from the current HTTP request.
/// </summary>
public static class HttpUserSessionFactory
{
    private const string SessionIdClaim = "sid";
    private const string SessionStateClaim = "session_state";
    private const string RoleClaim = "role";
    private const string TenantIdClaim = "tenant_id";

    public static ICurrentUserSession Create(IServiceProvider provider)
    {
        var httpContext = provider.GetRequiredService<IHttpContextAccessor>().HttpContext;

        if (httpContext is null)
        {
            return new CurrentUserSession();
        }

        var user = httpContext.User;
        var request = httpContext.Request;

        if (user.Identity?.IsAuthenticated != true)
        {
            return new CurrentUserSession(
                userId: null,
                tenantId: null,
                roles: null,
                sessionId: null,
                ipAddress: request.GetIpAddress()?.ToString(),
                userAgent: NullIfEmpty(request.GetUserAgent()));
        }

        return new CurrentUserSession(
            userId: ParseGuid(user.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? user.FindFirstValue(ClaimTypes.NameIdentifier)),
            tenantId: ParseGuid(user.FindFirstValue(TenantIdClaim)),
            roles: ParseRoles(user),
            sessionId: NullIfEmpty(user.FindFirstValue(SessionIdClaim) ?? user.FindFirstValue(SessionStateClaim)),
            ipAddress: request.GetIpAddress()?.ToString(),
            userAgent: NullIfEmpty(request.GetUserAgent()));
    }

    private static Guid? ParseGuid(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;

    private static List<UserRole> ParseRoles(ClaimsPrincipal user) =>
        user.FindAll(ClaimTypes.Role)
            .Concat(user.FindAll(RoleClaim))
            .Select(claim => Enum.TryParse<UserRole>(claim.Value, ignoreCase: true, out var role) ? role : (UserRole?)null)
            .OfType<UserRole>()
            .Distinct()
            .ToList();
}