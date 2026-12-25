namespace WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;

/// <summary>
///     Returned when a report is accepted for generation; poll <c>GET /reports/{exportId}</c> for the result.
/// </summary>
public sealed record ReportExportAcceptedResponse(
    Guid ExportId);