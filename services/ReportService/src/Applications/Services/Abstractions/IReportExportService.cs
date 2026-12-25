using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

/// <summary>
///     Defines PDF report export operations.
/// </summary>
public interface IReportExportService
{
    /// <summary>
    ///     Checks that the requester may export the data and registers a pending export.
    /// </summary>
    Task<ReportExportResponse> RequestAsync(
        Guid patientId,
        Guid requesterId,
        ReportType type,
        Guid? subjectId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves an export for the patient or for the user who requested it.
    /// </summary>
    Task<ReportDownloadResponse> GetAsync(
        Guid exportId,
        Guid requesterId,
        DateTimeOffset requestedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Renders the report of a pending export.
    /// </summary>
    Task<ReportExportResponse?> GenerateAsync(
        Guid exportId,
        DateTimeOffset requestedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks a pending export as failed; used when generation keeps failing after all retries.
    /// </summary>
    Task FailAsync(
        Guid exportId,
        string reason,
        DateTimeOffset failedAt,
        CancellationToken cancellationToken);
}