
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;

/// <summary>
///     Defines identity and user session management operations.
/// </summary>
public interface IIdentityService
{
    /// <summary>
    ///     Creates a new user account.
    /// </summary>
    Task<Guid> CreateUserAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        UserRole role,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Authenticates a user and issues an access and refresh token pair.
    /// </summary>
    Task<TokensPairResponse> LoginAsync(
        string email,
        string password,
        string? otpCode,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Renews the user's access and refresh tokens.
    /// </summary>
    Task<TokensPairResponse> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Terminates the session associated with the specified refresh token.
    /// </summary>
    Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Terminates all active sessions belonging to a user.
    /// </summary>
    Task LogoutAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Terminates a specific user session.
    /// </summary>
    Task TerminateSessionAsync(
        string sessionId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves all active sessions belonging to a user.
    /// </summary>
    Task<IReadOnlyList<UserSessionResponse>> GetUserSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Confirms the user's email address.
    /// </summary>
    Task ConfirmEmailAsync(
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Updates the user's profile information.
    /// </summary>
    Task UpdateUserAsync(
        Guid userId,
        string email,
        string firstName,
        string lastName,
        bool? emailVerified,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Replaces the user's current role with a new role.
    /// </summary>
    Task ReplaceUserRoleAsync(
        Guid userId,
        UserRoleTypes currentRole,
        UserRoleTypes newRole,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Resets the user's password.
    /// </summary>
    Task ResetPasswordAsync(
        Guid userId,
        string newPassword,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Deletes the specified user account.
    /// </summary>
    Task DeleteUserAsync(
        Guid userId,
        CancellationToken cancellationToken);
}