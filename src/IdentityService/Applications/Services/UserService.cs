using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.IdentityService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services;

public sealed class UserService(
    IRepository<User, Guid> userRepository,
    IIdentityService identityService,
    IEmailVerificationTokenService emailVerificationTokens,
    ILogger<UserService> logger) : IUserService
{
    /// <inheritdoc />
    public async Task<UserVerificationResponse> RegisterAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        string sex,
        DateOnly birthDate,
        DateTimeOffset createdAt,
        UserRole role = UserRole.Patient,
        bool isSubscribedToNotifications = true,
        CancellationToken cancellationToken = default)
    {
        var userEmail = Email.Of(email);
        var userFirstName = FirstName.Of(firstName);
        var userLastName = LastName.Of(lastName);
        var userSex = Sex.Of(sex);
        var userBirthDate = BirthDate.Of(birthDate);
        var userCreatedAt = UtcTimestamp.Of(createdAt);

        var emailExists = await userRepository.ExistsAsync(u => u.Email == userEmail, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException($"User with email '{userEmail.Value}' already exists.");
        }

        var keycloakUserId = await identityService.CreateUserAsync(
            userEmail.Value,
            password,
            userFirstName.Value,
            userLastName.Value,
            role,
            cancellationToken);

        try
        {
            var user = User.Create(
                UserId.Of(keycloakUserId),
                userEmail,
                userFirstName,
                userLastName,
                userSex,
                userBirthDate,
                userCreatedAt,
                role,
                isSubscribedToNotifications);

            await userRepository.CreateAsync(user, cancellationToken);

            logger.LogInformation("User {UserId} registered with role {Role}", user.Id, user.Role);

            var verification = emailVerificationTokens.CreateLink(user.Id.Value, user.Email.Value, createdAt);

            return new UserVerificationResponse(user.ToResponse(), verification.Link, verification.ExpiresAt);
        }
        catch (Exception exception)
        {
            await RollbackKeycloakUserAsync(keycloakUserId, exception);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<AuthResponse> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var userEmail = Email.Of(email);
        var tokens = await identityService.LoginAsync(userEmail.Value, password, cancellationToken);

        var user = await userRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(u => u.Email == userEmail)
            .SingleOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            logger.LogWarning("An authenticated Keycloak user was not found in the local database");
        }
        else
        {
            logger.LogInformation("User {UserId} logged in", user.Id);
        }

        return new AuthResponse(tokens, user?.ToResponse());
    }

    /// <inheritdoc />
    public Task<TokensPairResponse> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken) =>
        identityService.RefreshTokenAsync(refreshToken, cancellationToken);

    /// <inheritdoc />
    public async Task<UserResponse> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(userId, cancellationToken);
        return user.ToResponse();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<UserSessionResponse>> GetUserSessionsAsync(
        Guid userId,
        string? currentSessionId,
        CancellationToken cancellationToken)
    {
        await EnsureUserExistsAsync(userId, cancellationToken);

        var sessions = await identityService.GetUserSessionsAsync(userId, cancellationToken);

        return sessions
            .Select(s => s with { IsCurrent = IsSameSession(s.Id, currentSessionId) })
            .OrderByDescending(s => s.LastAccessAt)
            .ToArray();
    }

    /// <inheritdoc />
    public async Task<UserSessionResponse> GetCurrentSessionAsync(
        Guid userId,
        string? currentSessionId,
        CancellationToken cancellationToken)
    {
        var sessions = await GetUserSessionsAsync(
            userId,
            RequireSessionId(currentSessionId),
            cancellationToken);

        return sessions.FirstOrDefault(s => s.IsCurrent)
            ?? throw new NotFoundException("Current session was not found.");
    }

    /// <inheritdoc />
    public async Task TerminateSessionAsync(
        Guid userId,
        string sessionId,
        CancellationToken cancellationToken)
    {
        var sessions = await identityService.GetUserSessionsAsync(userId, cancellationToken);

        if (!sessions.Any(s => IsSameSession(s.Id, sessionId)))
        {
            throw new NotFoundException($"Session '{sessionId}' was not found.");
        }

        await identityService.TerminateSessionAsync(sessionId, cancellationToken);
        logger.LogInformation("Session {SessionId} of user {UserId} terminated", sessionId, userId);
    }

    /// <inheritdoc />
    public async Task<int> TerminateOtherSessionsAsync(
        Guid userId,
        string? currentSessionId,
        CancellationToken cancellationToken)
    {
        var current = RequireSessionId(currentSessionId);

        var sessions = await identityService.GetUserSessionsAsync(userId, cancellationToken);
        var others = sessions.Where(s => !IsSameSession(s.Id, current)).ToArray();

        await Task.WhenAll(others.Select(s => identityService.TerminateSessionAsync(s.Id, cancellationToken)));

        logger.LogInformation("{Count} other sessions of user {UserId} terminated", others.Length, userId);
        return others.Length;
    }

    /// <inheritdoc />
    public async Task<UserResponse> ConfirmEmailAsync(
        string token,
        DateTimeOffset confirmedAt,
        CancellationToken cancellationToken)
    {
        var userId = UserId.Of(emailVerificationTokens.ReadUserId(token));

        var user = await userRepository
            .Where(u => u.Id == userId)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new BadRequestException("Verification token is invalid.");

        emailVerificationTokens.Validate(token, user.Email.Value, confirmedAt);

        if (!user.IsEmailConfirmed)
        {
            user.ConfirmEmail();

            await identityService.ConfirmEmailAsync(user.Id.Value, cancellationToken);
            await userRepository.UpdateAsync(user, cancellationToken);

            logger.LogInformation("Email confirmed for user {UserId}", user.Id);
        }

        return user.ToResponse();
    }

    /// <inheritdoc />
    public async Task<EmailVerificationResponse> GenerateEmailVerificationLinkAsync(
        Guid userId,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(userId, cancellationToken);

        if (user.IsEmailConfirmed)
        {
            throw new ConflictException("Email is already confirmed.");
        }

        var verification = emailVerificationTokens.CreateLink(user.Id.Value, user.Email.Value, createdAt);

        return new EmailVerificationResponse(
            user.Id.Value,
            user.Email.Value,
            user.FirstName.Value,
            user.LastName.Value,
            user.IsSubscribedToNotifications,
            verification.Link,
            verification.ExpiresAt);
    }

    /// <inheritdoc />
    public async Task<UserVerificationResponse> ChangeEmailAsync(
        Guid userId,
        string newEmail,
        DateTimeOffset changedAt,
        CancellationToken cancellationToken)
    {
        var newUserEmail = Email.Of(newEmail);
        var user = await FindUserAsync(userId, cancellationToken);

        if (user.Email == newUserEmail)
        {
            throw new BadRequestException("The new email address is the same as the current one.");
        }

        var emailInUse = await userRepository.ExistsAsync(
            u => u.Email == newUserEmail && u.Id != user.Id,
            cancellationToken);

        if (emailInUse)
        {
            throw new ConflictException($"Email '{newUserEmail.Value}' is already in use.");
        }

        var previousEmail = user.Email;
        var wasConfirmed = user.IsEmailConfirmed;

        user.ChangeEmail(newUserEmail);

        await identityService.UpdateUserAsync(
            user.Id.Value,
            user.Email.Value,
            user.FirstName.Value,
            user.LastName.Value,
            emailVerified: false,
            cancellationToken);

        try
        {
            await userRepository.UpdateAsync(user, cancellationToken);
        }
        catch (Exception exception)
        {
            await TryRevertEmailAsync(user, previousEmail, wasConfirmed, exception);
            throw;
        }

        logger.LogInformation("Email changed for user {UserId}", user.Id);

        var verification = emailVerificationTokens.CreateLink(user.Id.Value, user.Email.Value, changedAt);
        return new UserVerificationResponse(user.ToResponse(), verification.Link, verification.ExpiresAt);
    }

    /// <inheritdoc />
    public async Task<UserResponse> ChangeRoleAsync(
        Guid userId,
        UserRole newRole,
        CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(userId, cancellationToken);

        if (user.HasRole(newRole))
        {
            return user.ToResponse();
        }

        var previousRole = user.Role;
        user.ChangeRole(newRole);

        await identityService.ReplaceUserRoleAsync(user.Id.Value, previousRole, user.Role, cancellationToken);

        try
        {
            await userRepository.UpdateAsync(user, cancellationToken);
        }
        catch (Exception exception)
        {
            await TryRevertRoleAsync(user, previousRole, exception);
            throw;
        }

        logger.LogInformation(
            "Role changed from {PreviousRole} to {NewRole} for user {UserId}",
            previousRole, user.Role, user.Id);

        return user.ToResponse();
    }

    private async Task<User> FindUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var uid = UserId.Of(userId);

        return await userRepository
            .Where(u => u.Id == uid)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"User {userId} was not found.");
    }

    private async Task EnsureUserExistsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var uid = UserId.Of(userId);

        if (!await userRepository.ExistsAsync(u => u.Id == uid, cancellationToken))
        {
            throw new NotFoundException($"User {userId} was not found.");
        }
    }

    private static string RequireSessionId(string? sessionId) =>
        string.IsNullOrWhiteSpace(sessionId)
            ? throw new BadRequestException("The current session could not be determined from the access token.")
            : sessionId;

    private static bool IsSameSession(string left, string? right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    private async Task RollbackKeycloakUserAsync(
        Guid keycloakUserId,
        Exception cause)
    {
        logger.LogError(cause, "Failed to persist user {UserId}, rolling back in Keycloak", keycloakUserId);

        try
        {
            await identityService.DeleteUserAsync(keycloakUserId, CancellationToken.None);
        }
        catch (Exception rollbackException)
        {
            logger.LogError(rollbackException, "Failed to delete user {UserId} from Keycloak during rollback", keycloakUserId);
        }
    }

    private async Task TryRevertEmailAsync(
        User user,
        Email previousEmail,
        bool wasConfirmed,
        Exception cause)
    {
        logger.LogError(cause, "Failed to persist the new email of user {UserId}, reverting Keycloak", user.Id);

        try
        {
            await identityService.UpdateUserAsync(
                user.Id.Value,
                previousEmail.Value,
                user.FirstName.Value,
                user.LastName.Value,
                wasConfirmed,
                CancellationToken.None);
        }
        catch (Exception revertException)
        {
            logger.LogError(revertException, "Failed to revert the email of user {UserId} in Keycloak", user.Id);
        }
    }

    private async Task TryRevertRoleAsync(
        User user,
        UserRoleTypes previousRole,
        Exception cause)
    {
        logger.LogError(cause, "Failed to persist the new role of user {UserId}, reverting Keycloak", user.Id);

        try
        {
            await identityService.ReplaceUserRoleAsync(
                user.Id.Value,
                user.Role,
                previousRole,
                CancellationToken.None);
        }
        catch (Exception revertException)
        {
            logger.LogError(revertException, "Failed to revert the role of user {UserId} in Keycloak", user.Id);
        }
    }
}