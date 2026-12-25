namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

/// <summary>
///     Provides the access token of the current user, forwarded to ClinicalService.
/// </summary>
public interface IAccessTokenAccessor
{
    /// <summary>
    ///     Returns the bearer token of the current request.
    /// </summary>
    string? GetAccessToken();
}