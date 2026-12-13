
using Microsoft.Kiota.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Keycloak;

/// <summary>
///     Executes Keycloak Admin API calls and maps transport and API failures to exceptions.
/// </summary>
public static class KeycloakCall
{
    /// <summary>
    ///     Executes an API operation and maps any resulting exceptions.
    /// </summary>
    public static async Task<T> ExecuteAsync<T>(
        Func<Task<T>> action,
        CancellationToken cancellationToken,
        Func<int, Exception?>? mapStatus = null)
    {
        try
        {
            return await action();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ExternalTimeoutException("Keycloak Admin API timed out.");
        }
        catch (HttpRequestException)
        {
            throw new ExternalUnavailableException("Keycloak Admin API is unavailable.");
        }
        catch (ApiException exception)
        {
            throw mapStatus?.Invoke(exception.ResponseStatusCode) ?? DefaultMap(exception.ResponseStatusCode);
        }
    }

    /// <summary>
    ///     Executes an API operation that does not return a result.
    /// </summary>
    public static Task ExecuteAsync(
        Func<Task> action,
        CancellationToken cancellationToken,
        Func<int, Exception?>? mapStatus = null) =>
        ExecuteAsync<bool>(
            async () =>
            {
                await action();
                return true;
            },
            cancellationToken,
            mapStatus);

    public static Func<int, Exception?> OnNotFound(string message) =>
        status => status == 404 ? new NotFoundException(message) : null;

    private static Exception DefaultMap(int status) => status switch
    {
        401 or 403 => new ExternalAuthException("Keycloak Admin API authorization failed."),
        404 => new NotFoundException("Requested resource was not found in Identity Provider."),
        429 => new TooManyRequestsException("Too many requests to Identity Provider."),
        >= 500 => new ExternalUnavailableException($"Keycloak Admin API error (HTTP {status})."),
        _ => new ExternalClientException($"Keycloak Admin API failed (HTTP {status}).")
    };
}