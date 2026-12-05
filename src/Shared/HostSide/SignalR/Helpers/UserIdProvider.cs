using Microsoft.AspNetCore.SignalR;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WhatCouldPossiblyGoWrong.Shared.HostSide.SignalR.Helpers;

/// <summary>
///     Provides a user ID for SignalR connections based on JWT claims.
/// </summary>
public sealed class UserIdProvider : IUserIdProvider
{
    /// <inheritdoc />
    public string? GetUserId(HubConnectionContext connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        var user = connection.User;

        return user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}