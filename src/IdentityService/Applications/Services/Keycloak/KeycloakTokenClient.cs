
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
    private const string InvalidGrantError = "invalid_grant";
    private const string InvalidClientError = "invalid_client";
    private const string UnauthorizedClientError = "unauthorized_client";

    private readonly KeycloakOptions _keycloakOptions = keycloakOptions.Value;

    /// <summary>
    ///     Authenticates a user and retrieves an access and refresh token pair.
    /// </summary>
    public async Task<TokensPairResponse> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["username"] = email,
            ["password"] = password,
            ["scope"] = "openid profile email"
        };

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

        var error = ReadError(body);

        throw error.Code == InvalidGrantError
            ? new UnauthorizedException("Invalid or expired refresh token.")
            : MapTokenEndpointError(status, error, "Too many refresh requests.", "token refresh");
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
    /// <remarks>
    ///     Only <c>invalid_grant</c> means wrong credentials. Other errors, such as <c>invalid_scope</c>
    ///     or <c>invalid_client</c>, are configuration problems and must not look like a wrong password.
    /// </remarks>
    private static Exception MapLoginError(HttpStatusCode status, string body)
    {
        var error = ReadError(body);

        if (error.Code != InvalidGrantError)
        {
            return MapTokenEndpointError(status, error, "Too many login attempts.", "login");
        }

        if (error.Description?.Contains("Account disabled", StringComparison.OrdinalIgnoreCase) == true)
        {
            return new ForbiddenException("User account is disabled.");
        }

        if (error.Description?.Contains("not fully set up", StringComparison.OrdinalIgnoreCase) == true)
        {
            return new ForbiddenException("User account requires additional actions before it can be used.");
        }

        return new UnauthorizedException("Invalid email or password.");
    }

    /// <summary>
    ///     Maps token endpoint errors that are not caused by the user's credentials.
    /// </summary>
    private static Exception MapTokenEndpointError(
        HttpStatusCode status,
        KeycloakError error,
        string tooManyRequestsMessage,
        string operation) =>
        status switch
        {
            HttpStatusCode.TooManyRequests =>
                new TooManyRequestsException(tooManyRequestsMessage),
            >= HttpStatusCode.InternalServerError =>
                new ExternalUnavailableException($"Keycloak error (HTTP {(int)status})."),
            _ when error.Code is InvalidClientError or UnauthorizedClientError =>
                new ExternalAuthException($"Keycloak rejected the client: {error.Code} ({error.Description})."),
            _ => new ExternalClientException(
                $"Keycloak {operation} failed (HTTP {(int)status}): {error.Code} ({error.Description}).")
        };

    /// <summary>
    ///     Reads the error code and description from a Keycloak error response.
    /// </summary>
    private static KeycloakError ReadError(string body)
    {
        try
        {
            return JsonSerializer.Deserialize<KeycloakError>(body) ?? new KeycloakError(null, null);
        }
        catch (JsonException)
        {
            return new KeycloakError(null, null);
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
        [property: JsonPropertyName("error")] string? Code,
        [property: JsonPropertyName("error_description")] string? Description);
}