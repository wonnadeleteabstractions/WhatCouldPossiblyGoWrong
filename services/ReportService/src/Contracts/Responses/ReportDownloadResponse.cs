namespace WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;

/// <summary>
///     A report export together with the URL to download the report from, once it is ready.
/// </summary>
public sealed record ReportDownloadResponse(
    ReportExportResponse Export,
    string? DownloadUrl);