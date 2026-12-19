using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Keycloak;

/// <summary>
///     Obtains and caches the service account access token used to call the Keycloak Admin API.
/// </summary>
public sealed class KeycloakServiceAccountTokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<KeycloakOptions> keycloakOptions,
    TimeProvider timeProvider) : IDisposable
{
    private const string TokenPath = "protocol/openid-connect/token";

    private static readonly TimeSpan ExpirationMargin = TimeSpan.FromSeconds(30);

    private readonly KeycloakOptions _keycloakOptions = keycloakOptions.Value;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private string? _accessToken;
    private DateTimeOffset _expiresAt;

    /// <summary>
    ///     Returns a valid service account access token, requesting a new one when the cached token is about to expire.
    /// </summary>
    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (TryGetCachedToken(out var cachedToken))
        {
            return cachedToken;
        }

        await _lock.WaitAsync(cancellationToken);

        try
        {
            if (TryGetCachedToken(out cachedToken))
            {
                return cachedToken;
            }

            var (accessToken, expiresIn) = await RequestTokenAsync(cancellationToken);

            _accessToken = accessToken;
            _expiresAt = timeProvider.GetUtcNow().AddSeconds(expiresIn).Subtract(ExpirationMargin);

            return accessToken;
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose() => _lock.Dispose();

    private bool TryGetCachedToken(out string accessToken)
    {
        accessToken = _accessToken ?? string.Empty;
        return _accessToken is not null && timeProvider.GetUtcNow() < _expiresAt;
    }

    private async Task<(string AccessToken, int ExpiresIn)> RequestTokenAsync(CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _keycloakOptions.Resource,
            ["client_secret"] = _keycloakOptions.Secret
        };

        var httpClient = httpClientFactory.CreateClient(KeycloakIdentityService.HttpClientName);

        try
        {
            using var content = new FormUrlEncodedContent(form);
            using var response = await httpClient.PostAsync(TokenPath, content, cancellationToken);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw response.StatusCode switch
                {
                    HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                        new ExternalAuthException("Keycloak service account authentication failed."),
                    >= HttpStatusCode.InternalServerError =>
                        new ExternalUnavailableException($"Keycloak error (HTTP {(int)response.StatusCode})."),
                    _ => new ExternalClientException(
                        $"Keycloak service account token request failed (HTTP {(int)response.StatusCode}).")
                };
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var token = JsonSerializer.Deserialize<ServiceAccountTokenResponse>(body);

            return string.IsNullOrWhiteSpace(token?.AccessToken)
                ? throw new ExternalClientException("Keycloak returned an empty service account token.")
                : (token.AccessToken, token.ExpiresIn);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ExternalTimeoutException("Keycloak request timed out.");
        }
        catch (HttpRequestException)
        {
            throw new ExternalUnavailableException("Keycloak service is unavailable.");
        }
        catch (JsonException)
        {
            throw new ExternalClientException("Keycloak returned an unreadable service account token response.");
        }
    }

    /// <summary>
    ///     Represents the client credentials token response returned by Keycloak.
    /// </summary>
    private sealed record ServiceAccountTokenResponse(
        [property: JsonPropertyName("access_token")] string? AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);
}
