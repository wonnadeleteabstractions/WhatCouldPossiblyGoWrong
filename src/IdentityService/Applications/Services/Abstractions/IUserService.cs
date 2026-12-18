using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;

/// <summary>
///     Defines operations for managing users.
/// </summary>
public interface IUserService
{
    /// <summary>
    ///     Registers a new user.
    /// </summary>
    Task<UserVerificationResponse> RegisterAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        string sex,
        DateOnly birthDate,
        DateTimeOffset createdAt,
        UserRole role = UserRole.Patient,
        bool isSubscribedToNotifications = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Authenticates a user.
    /// </summary>
    Task<AuthResponse> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Renews the user's access and refresh tokens.
    /// </summary>
    Task<TokensPairResponse> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves a user by identifier.
    /// </summary>
    Task<UserResponse> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves all active sessions of a user.
    /// </summary>
    Task<IReadOnlyList<UserSessionResponse>> GetUserSessionsAsync(
        Guid userId,
        string? currentSessionId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves the current session of a user.
    /// </summary>
    Task<UserSessionResponse> GetCurrentSessionAsync(
        Guid userId,
        string? currentSessionId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Terminates a specific user session.
    /// </summary>
    Task TerminateSessionAsync(
        Guid userId,
        string sessionId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Terminates all user sessions except the current one.
    /// </summary>
    Task<int> TerminateOtherSessionsAsync(
        Guid userId,
        string? currentSessionId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Confirms a user's email address.
    /// </summary>
    Task<UserResponse> ConfirmEmailAsync(
        string token,
        DateTimeOffset confirmedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Generates an email verification link for a user.
    /// </summary>
    Task<EmailVerificationResponse> GenerateEmailVerificationLinkAsync(
        Guid userId,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Changes a user's email address.
    /// </summary>
    Task<UserVerificationResponse> ChangeEmailAsync(
        Guid userId,
        string newEmail,
        DateTimeOffset changedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Changes a user's role.
    /// </summary>
    Task<UserResponse> ChangeRoleAsync(
        Guid userId,
        UserRole newRole,
        CancellationToken cancellationToken);
}