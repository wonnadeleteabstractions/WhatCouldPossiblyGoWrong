using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json.Serialization;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services;

public sealed class KeycloakIdentityService(
    KeycloakIdentityService adminClient,
    HttpClient httpClient,
    IOptions<KeycloakOptions> keycloakOptions,
    ILogger<KeycloakIdentityService> logger) : IIdentityService
{
    public async Task<TokensPairResponse> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = _keycloakOptions.Resource,
            ["client_secret"] = _keycloakOptions.Secret,
            ["username"] = email,
            ["password"] = password,
            ["scope"] = "openid profile email"
        };

        return await RequestTokensAsync(form, "Ivalid email or password.", cancellationToken);
    }

    public async Task<TokensPairResponse> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = _keycloakOptions.Resource,
            ["client_secret"] = _keycloakOptions.Secret,
            ["refresh_token"] = refreshToken
        };

        return await RequestTokensAsync(form, "Invalid or expired refresh token.", cancellationToken);
    }

    public async Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var logoutUrl = $"{_keycloakOptions.AuthServerUrl.TrimEnd('/')}/realms/{_keycloakOptions.Realm}/protocol/openid-connect/logout";

        var form = new Dictionary<string, string>
        {
            ["client_id"] = _keycloakOptions.Resource,
            ["client_secret"] = _keycloakOptions.Secret,
            ["refresh_token"] = refreshToken
        };

        using var response = await SendFormAsync(logoutUrl, form, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var errorPayload = await TryReadOAuthErrorAsync(response, cancellationToken);

        if (errorPayload?.Error is "invalid_client" or "unauthorized_client")
        {
            throw new ExternalAuthException("Keycloak client authentication failed during logout.");
        }

        throw response.StatusCode switch
        {
            HttpStatusCode.BadRequest => new BadRequestException("Invalid refresh token."),
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                new ExternalAuthException("Keycloak client is not authorized to terminate sessions."),
            HttpStatusCode.TooManyRequests =>
                new TooManyRequestsException("Too many logout requests. Please try again later."),
            >= HttpStatusCode.InternalServerError =>
                new ExternalUnavailableException($"Keycloak returned server error (HTTP {(int)response.StatusCode})."),
            _ => new ExternalClientException($"Keycloak logout failed (HTTP {(int)response.StatusCode}).")
        };
    }

    private readonly KeycloakOptions _keycloakOptions = keycloakOptions.Value;

    private async Task<TokensPairResponse> RequestTokensAsync(
        Dictionary<string, string> form,
        string invalidGrantMessage,
        CancellationToken cancellationToken)
    {
        var tokenUrl = $"{_keycloakOptions.AuthServerUrl.TrimEnd('/')}/realms/{_keycloakOptions.Realm}/protocol/openid-connect/token";
        using var response = await SendFormAsync(tokenUrl, form, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorPayload = await TryReadOAuthErrorAsync(response, cancellationToken);

            if (errorPayload?.Error is "invalid_client" or "unauthorized_client")
            {
                throw new ExternalAuthException("Keycloak client authentication failed.");
            }

            throw response.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest =>
                    new UnauthorizedException(invalidGrantMessage),
                HttpStatusCode.Forbidden =>
                    new ForbiddenException("User account is disabled or access is forbidden."),
                HttpStatusCode.TooManyRequests =>
                    new TooManyRequestsException("Too many authentication attempts. Please try again later."),
                >= HttpStatusCode.InternalServerError =>
                    new ExternalUnavailableException($"Keycloak returned server error (HTTP {(int)response.StatusCode})."),
                _ => new ExternalClientException($"Keycloak token request failed (HTTP {(int)response.StatusCode}).")
            };
        }

        var payload = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>(cancellationToken)
            ?? throw new ExternalClientException("Empty token response received from Keycloak.");

        return new TokensPairResponse(
            payload.AccessToken,
            payload.RefreshToken,
            payload.ExpiresIn,
            payload.RefreshExpiresIn,
            payload.TokenType);
    }

    private async Task<HttpResponseMessage> SendFormAsync(
        string url,
        Dictionary<string, string> form,
        CancellationToken cancellationToken)
    {
        using var content = new FormUrlEncodedContent(form);

        try
        {
            return await httpClient.PostAsync(url, content, cancellationToken);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ExternalTimeoutException("Keycloak request timed out.");
        }
        catch (HttpRequestException)
        {
            throw new ExternalUnavailableException("Keycloak service is unavailable.");
        }
    }

    private static async Task<KeycloakErrorResponse?> TryReadOAuthErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<KeycloakErrorResponse>(cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    private sealed record KeycloakTokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("refresh_token")] string RefreshToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn,
        [property: JsonPropertyName("refresh_expires_in")] int RefreshExpiresIn,
        [property: JsonPropertyName("token_type")] string TokenType);

    private sealed record KeycloakErrorResponse(
        [property: JsonPropertyName("error")] string? Error,
        [property: JsonPropertyName("error_description")] string? ErrorDescription);
}