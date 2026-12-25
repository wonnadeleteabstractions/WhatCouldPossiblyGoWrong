using System.Net.Http.Headers;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Clients;

/// <summary>
///     Forwards the bearer token of the current user to ClinicalService.
/// </summary>
public sealed class ForwardAccessTokenHandler(
    IAccessTokenAccessor accessTokenAccessor) : DelegatingHandler
{
    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = accessTokenAccessor.GetAccessToken();

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}