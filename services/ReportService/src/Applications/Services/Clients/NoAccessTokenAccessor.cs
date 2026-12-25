using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Clients;

/// <summary>
///     Default accessor for hosts without HTTP requests (the consumers host): there is no user token.
/// </summary>
public sealed class NoAccessTokenAccessor : IAccessTokenAccessor
{
    /// <inheritdoc />
    public string? GetAccessToken() => null;
}