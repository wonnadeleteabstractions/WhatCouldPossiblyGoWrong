using Keycloak.AuthServices.Sdk.Kiota.Admin;
using Keycloak.AuthServices.Sdk.Kiota.Admin.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Kiota.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Keycloak;

/// <summary>
///     Identity service which is using external identity provider named Keycloak.
/// </summary>
/// <remarks>
///     I used this documentation for REST API usage: https://www.keycloak.org/securing-apps/oidc-layers.
///     For source generated API client I used library from Kiota.
/// </remarks>
public sealed class KeycloakIdentityService(
    KeycloakAdminApiClient adminClient,
    KeycloakTokenClient tokenClient,
    IOptions<KeycloakOptions> keycloakOptions,
    ILogger<KeycloakIdentityService> logger)
    : IIdentityService
{
    public const string HttpClientName = "Keycloak";

    private readonly string _realm = keycloakOptions.Value.Realm;

    /// <inheritdoc />
    public async Task<Guid> CreateUserAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        UserRole role,
        CancellationToken cancellationToken)
    {
        var roleName = role.ToString();

        var userRepresentation = new UserRepresentation
        {
            Username = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Enabled = true,
            EmailVerified = false,
            Credentials =
            [
                new CredentialRepresentation { Type = "password", Value = password, Temporary = false }
            ]
        };

        return await KeycloakCall.ExecuteAsync(async () =>
        {
            var roleRepresentation = await adminClient.Admin.Realms[_realm].Roles[roleName]
                .GetAsync(cancellationToken: cancellationToken)
                ?? throw new ExternalClientException($"Realm role '{roleName}' does not exist in Keycloak.");

            await adminClient.Admin.Realms[_realm].Users
                .PostAsync(userRepresentation, cancellationToken: cancellationToken);

            try
            {
                var userId = await FindUserIdAsync(email, cancellationToken)
                    ?? throw new ExternalClientException("Created user ID could not be retrieved from Keycloak.");

                await adminClient.Admin.Realms[_realm].Users[userId.ToString()]
                    .RoleMappings.Realm.PostAsync([roleRepresentation], cancellationToken: cancellationToken);

                return userId;
            }
            catch
            {
                await RollbackCreatedUserAsync(email);
                throw;
            }
        },
        cancellationToken,
        status => status switch
        {
            400 => new BadRequestException("Invalid user data or weak password."),
            404 => new ExternalClientException($"Realm role '{roleName}' was not found in Keycloak."),
            409 => new ConflictException($"User with email '{email}' already exists."),
            _ => null
        });
    }

    /// <inheritdoc />
    public Task<TokensPairResponse> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken) =>
        tokenClient.LoginAsync(email, password, cancellationToken);

    /// <inheritdoc />
    public Task<TokensPairResponse> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken) =>
        tokenClient.RefreshAsync(refreshToken, cancellationToken);

    /// <inheritdoc />
    public Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken) =>
        tokenClient.LogoutAsync(refreshToken, cancellationToken);

    /// <inheritdoc />
    public Task LogoutAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        KeycloakCall.ExecuteAsync(
            () => adminClient.Admin.Realms[_realm].Users[userId.ToString()]
                .Logout.PostAsync(cancellationToken: cancellationToken),
            cancellationToken,
            KeycloakCall.OnNotFound($"User '{userId}' was not found in Keycloak."));

    /// <inheritdoc />
    public Task TerminateSessionAsync(
        string sessionId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            throw new BadRequestException("Session ID cannot be empty.");
        }

        return KeycloakCall.ExecuteAsync(async () =>
        {
            try
            {
                await adminClient.Admin.Realms[_realm].Sessions[sessionId]
                    .DeleteAsync(cancellationToken: cancellationToken);
            }
            catch (ApiException exception) when (exception.ResponseStatusCode == 404)
            {
                // The session is already gone.
            }
        }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<UserSessionResponse>> GetUserSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var sessions = await KeycloakCall.ExecuteAsync(
            () => adminClient.Admin.Realms[_realm].Users[userId.ToString()]
                .Sessions.GetAsync(cancellationToken: cancellationToken),
            cancellationToken,
            KeycloakCall.OnNotFound($"User '{userId}' was not found in Keycloak."));

        return sessions?
            .Where(s => !string.IsNullOrWhiteSpace(s.Id))
            .Select(s => new UserSessionResponse(
                s.Id!,
                s.IpAddress,
                FromUnixMilliseconds(s.Start),
                FromUnixMilliseconds(s.LastAccess),
                s.Clients?.AdditionalData?.Values
                    .Select(v => v?.ToString())
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Cast<string>()
                    .ToArray() ?? []))
            .ToArray() ?? [];
    }

    /// <inheritdoc />
    public Task ConfirmEmailAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        UpdateRepresentationAsync(userId, new UserRepresentation { EmailVerified = true }, cancellationToken);

    /// <inheritdoc />
    public Task UpdateUserAsync(
        Guid userId,
        string email,
        string firstName,
        string lastName,
        bool? emailVerified,
        CancellationToken cancellationToken) =>
        UpdateRepresentationAsync(
            userId,
            new UserRepresentation
            {
                Username = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailVerified = emailVerified
            },
            cancellationToken,
            status => status switch
            {
                400 => new BadRequestException("Invalid user profile data."),
                409 => new ConflictException($"Email '{email}' is already taken in Keycloak."),
                _ => null
            });

    /// <inheritdoc />
    public Task ReplaceUserRoleAsync(
        Guid userId,
        UserRoleTypes currentRole,
        UserRoleTypes newRole,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(newRole.Id))
        {
            throw new ExternalClientException("Target Keycloak role ID is empty.");
        }

        return KeycloakCall.ExecuteAsync(async () =>
        {
            var user = adminClient.Admin.Realms[_realm].Users[userId.ToString()];

            var newRepresentation = await adminClient.Admin.Realms[_realm].Roles[newRole.Id]
                .GetAsync(cancellationToken: cancellationToken)
                ?? throw new ExternalClientException($"Realm role '{newRole.Id}' does not exist in Keycloak.");

            // Add the new role first: a failure in between must never leave the user without a role.
            await user.RoleMappings.Realm.PostAsync([newRepresentation], cancellationToken: cancellationToken);

            if (!string.IsNullOrWhiteSpace(currentRole.Id) && currentRole.Id != newRole.Id)
            {
                var oldRepresentation = await adminClient.Admin.Realms[_realm].Roles[currentRole.Id]
                    .GetAsync(cancellationToken: cancellationToken);

                if (oldRepresentation is not null)
                {
                    await user.RoleMappings.Realm.DeleteAsync([oldRepresentation], cancellationToken: cancellationToken);
                }
            }
        },
        cancellationToken,
        KeycloakCall.OnNotFound($"User '{userId}' or role was not found in Keycloak."));
    }

    /// <inheritdoc />
    public Task ResetPasswordAsync(
        Guid userId,
        string newPassword,
        CancellationToken cancellationToken) =>
        KeycloakCall.ExecuteAsync(
            () => adminClient.Admin.Realms[_realm].Users[userId.ToString()].ResetPassword.PutAsync(
                new CredentialRepresentation { Type = "password", Value = newPassword, Temporary = false },
                cancellationToken: cancellationToken),
            cancellationToken,
            status => status switch
            {
                400 => new BadRequestException("New password does not meet policy requirements."),
                404 => new NotFoundException($"User '{userId}' was not found in Keycloak."),
                _ => null
            });

    /// <inheritdoc />
    public Task DeleteUserAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        KeycloakCall.ExecuteAsync(() => DeleteUserCoreAsync(userId, cancellationToken), cancellationToken);

    private Task UpdateRepresentationAsync(
        Guid userId,
        UserRepresentation representation,
        CancellationToken cancellationToken,
        Func<int, Exception?>? mapStatus = null) =>
        KeycloakCall.ExecuteAsync(
            () => adminClient.Admin.Realms[_realm].Users[userId.ToString()]
                .PutAsync(representation, cancellationToken: cancellationToken),
            cancellationToken,
            status => mapStatus?.Invoke(status)
                ?? KeycloakCall.OnNotFound($"User '{userId}' was not found in Keycloak.")(status));

    private async Task DeleteUserCoreAsync(Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            await adminClient.Admin.Realms[_realm].Users[userId.ToString()]
                .DeleteAsync(cancellationToken: cancellationToken);
        }
        catch (ApiException exception) when (exception.ResponseStatusCode == 404)
        {
            // Already deleted.
        }
    }

    private async Task<Guid?> FindUserIdAsync(string email, CancellationToken cancellationToken)
    {
        var users = await adminClient.Admin.Realms[_realm].Users.GetAsync(config =>
        {
            config.QueryParameters.Email = email;
            config.QueryParameters.Exact = true;
        }, cancellationToken: cancellationToken);

        return Guid.TryParse(users?.FirstOrDefault()?.Id, out var userId) ? userId : null;
    }

    private async Task RollbackCreatedUserAsync(string email)
    {
        try
        {
            var userId = await FindUserIdAsync(email, CancellationToken.None);

            if (userId is not null)
            {
                await DeleteUserCoreAsync(userId.Value, CancellationToken.None);
                logger.LogWarning("Keycloak user {UserId} was rolled back after a failed creation", userId);
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to roll back a partially created Keycloak user");
        }
    }

    private static DateTimeOffset FromUnixMilliseconds(long? value) =>
        value.HasValue ? DateTimeOffset.FromUnixTimeMilliseconds(value.Value) : DateTimeOffset.MinValue;
}