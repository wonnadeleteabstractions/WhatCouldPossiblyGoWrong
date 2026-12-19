using System.Net.Http.Headers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Keycloak;

/// <summary>
///     Attaches the service account access token to Keycloak Admin API requests.
/// </summary>
public sealed class KeycloakAdminAuthorizationHandler(
    KeycloakServiceAccountTokenProvider tokenProvider)
    : DelegatingHandler
{
    private const string BearerScheme = "Bearer";

    /// <inheritdoc />
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var accessToken = await tokenProvider.GetAccessTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue(BearerScheme, accessToken);

        return await base.SendAsync(request, cancellationToken);
    }
}
