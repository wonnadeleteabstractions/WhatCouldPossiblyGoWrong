using Microsoft.Net.Http.Headers;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Authentication;

/// <summary>
///     Reads the bearer token of the current HTTP request.
/// </summary>
public sealed class HttpContextAccessTokenAccessor(
    IHttpContextAccessor httpContextAccessor) : IAccessTokenAccessor
{
    private const string BearerPrefix = "Bearer ";

    /// <inheritdoc />
    public string? GetAccessToken()
    {
        var header = httpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString();

        return header is not null && header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase)
            ? header[BearerPrefix.Length..].Trim()
            : null;
    }
}