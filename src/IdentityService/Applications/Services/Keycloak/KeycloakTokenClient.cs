
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Keycloak;

/// <summary>
///     Handles Keycloak authentication, token renewal, and logout requests.
/// </summary>
public sealed class KeycloakTokenClient(
    IHttpClientFactory httpClientFactory,
    IOptions<KeycloakOptions> keycloakOptions)
{
    private const string TokenPath = "protocol/openid-connect/token";
    private const string LogoutPath = "protocol/openid-connect/logout";

    private readonly KeycloakOptions _keycloakOptions = keycloakOptions.Value;

    /// <summary>
    ///     Authenticates a user and retrieves an access and refresh token pair.
    /// </summary>
    public async Task<TokensPairResponse> LoginAsync(
        string email,
        string password,
        string? otpCode,
        CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["username"] = email,
            ["password"] = password,
            ["scope"] = "openid profile email"
        };

        if (!string.IsNullOrWhiteSpace(otpCode))
        {
            form["totp"] = otpCode.Trim();
        }

        var (status, body) = await PostFormAsync(TokenPath, form, cancellationToken);

        return status == HttpStatusCode.OK
            ? ParseTokens(body)
            : throw MapLoginError(status, body);
    }

    /// <summary>
    ///     Renews the access and refresh tokens using an existing refresh token.
    /// </summary>
    public async Task<TokensPairResponse> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["refresh_token"] = refreshToken
        };

        var (status, body) = await PostFormAsync(TokenPath, form, cancellationToken);

        if (status == HttpStatusCode.OK)
        {
            return ParseTokens(body);
        }

        throw status switch
        {
            HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized =>
                new UnauthorizedException("Invalid or expired refresh token."),
            HttpStatusCode.TooManyRequests =>
                new TooManyRequestsException("Too many refresh requests."),
            >= HttpStatusCode.InternalServerError =>
                new ExternalUnavailableException($"Keycloak error (HTTP {(int)status})."),
            _ => new ExternalClientException($"Keycloak token refresh failed (HTTP {(int)status}).")
        };
    }

    /// <summary>
    ///     Terminates the Keycloak session associated with the specified refresh token.
    /// </summary>
    public async Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string> { ["refresh_token"] = refreshToken };

        var (status, _) = await PostFormAsync(LogoutPath, form, cancellationToken);

        // 400 means the refresh token is already invalid or its session is gone: there is nothing left to log out.
        if ((int)status is >= 200 and < 300 || status == HttpStatusCode.BadRequest)
        {
            return;
        }

        throw status switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                new ExternalAuthException("Keycloak client authentication failed."),
            HttpStatusCode.TooManyRequests =>
                new TooManyRequestsException("Too many logout requests."),
            >= HttpStatusCode.InternalServerError =>
                new ExternalUnavailableException($"Keycloak error (HTTP {(int)status})."),
            _ => new ExternalClientException($"Keycloak logout failed (HTTP {(int)status}).")
        };
    }

    /// <summary>
    ///     Sends a form-encoded POST request to a Keycloak endpoint.
    /// </summary>
    private async Task<(HttpStatusCode Status, string Body)> PostFormAsync(
        string path,
        Dictionary<string, string> form,
        CancellationToken cancellationToken)
    {
        form["client_id"] = _keycloakOptions.Resource;
        form["client_secret"] = _keycloakOptions.Secret;

        var httpClient = httpClientFactory.CreateClient(KeycloakIdentityService.HttpClientName);

        try
        {
            using var content = new FormUrlEncodedContent(form);
            using var response = await httpClient.PostAsync(path, content, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            return (response.StatusCode, body);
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

    /// <summary>
    ///     Deserializes a Keycloak token response into the application token contract.
    /// </summary>
    private static TokensPairResponse ParseTokens(string body)
    {
        try
        {
            var tokens = JsonSerializer.Deserialize<KeycloakTokenResponse>(body)
                ?? throw new ExternalClientException("Empty token response from Keycloak.");

            return new TokensPairResponse(
                tokens.AccessToken,
                tokens.RefreshToken,
                tokens.ExpiresIn,
                tokens.RefreshExpiresIn,
                tokens.TokenType);
        }
        catch (JsonException)
        {
            throw new ExternalClientException("Keycloak returned an unreadable token response.");
        }
    }

    /// <summary>
    ///     Maps Keycloak authentication errors to application exceptions.
    /// </summary>
    private static Exception MapLoginError(HttpStatusCode status, string body)
    {
        var description = ReadErrorDescription(body);

        if (description.Contains("Account disabled", StringComparison.OrdinalIgnoreCase))
        {
            return new ForbiddenException("User account is disabled.");
        }

        if (description.Contains("not fully set up", StringComparison.OrdinalIgnoreCase))
        {
            return new ForbiddenException("User account requires additional actions before it can be used.");
        }

        return status switch
        {
            HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized =>
                new UnauthorizedException("Invalid email, password or verification code."),
            HttpStatusCode.TooManyRequests =>
                new TooManyRequestsException("Too many login attempts."),
            >= HttpStatusCode.InternalServerError =>
                new ExternalUnavailableException($"Keycloak error (HTTP {(int)status})."),
            _ => new ExternalClientException($"Keycloak login failed (HTTP {(int)status}).")
        };
    }

    /// <summary>
    ///     Extracts the error description from a Keycloak error response.
    /// </summary>
    private static string ReadErrorDescription(string body)
    {
        try
        {
            return JsonSerializer.Deserialize<KeycloakError>(body)?.Description ?? string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }

    /// <summary>
    ///     Represents the token response returned by Keycloak.
    /// </summary>
    private sealed record KeycloakTokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("refresh_token")] string RefreshToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn,
        [property: JsonPropertyName("refresh_expires_in")] int RefreshExpiresIn,
        [property: JsonPropertyName("token_type")] string TokenType);

    /// <summary>
    ///     Represents an error response returned by Keycloak.
    /// </summary>
    private sealed record KeycloakError(
        [property: JsonPropertyName("error_description")] string? Description);
}