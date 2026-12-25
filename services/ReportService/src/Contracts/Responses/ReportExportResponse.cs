namespace WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;

/// <summary>
///     Represents a report export.
/// </summary>
public sealed record ReportExportResponse(
    Guid Id,
    Guid PatientId,
    Guid RequestedBy,
    string Type,
    Guid? SubjectId,
    string Status,
    string? FailureReason,
    DateTimeOffset RequestedAt,
    DateTimeOffset? CompletedAt);