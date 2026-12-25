namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

/// <summary>
///     Keeps generated reports.
/// </summary>
public interface IReportFileStorage
{
    /// <summary>
    ///     Stores the file and returns its ID.
    /// </summary>
    Task<Guid> UploadAsync(
        string fileName,
        string contentType,
        ReadOnlyMemory<byte> content,
        Guid uploadedBy,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns a short-lived URL the end user can download the file from.
    /// </summary>
    Task<string> GetDownloadUrlAsync(
        Guid fileId,
        CancellationToken cancellationToken);
}