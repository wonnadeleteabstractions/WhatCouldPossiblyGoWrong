using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ReportService.Domain.Aggregates;

/// <summary>
///     Represents a request to generate a PDF report and its outcome.
/// </summary>
public sealed class ReportExport
{
    /// <summary>Unique identifier of the export.</summary>
    public ReportExportId Id { get; }

    /// <summary>Identifier of the patient whose data the report contains.</summary>
    public PatientId PatientId { get; }

    /// <summary>Identifier of the user who requested the report.</summary>
    public RequesterId RequestedBy { get; }

    /// <summary>Kind of the report.</summary>
    public ReportType Type { get; }

    /// <summary>Record the report is generated for: the encounter or the referral; none for a medical card.</summary>
    public ReportSubjectId? SubjectId { get; }

    /// <summary>Source records of the report (JSON), loaded from ClinicalService when the report was requested.</summary>
    public ReportSource Source { get; }

    /// <summary>Current lifecycle status of the export.</summary>
    public ReportExportStatus Status { get; private set; }

    /// <summary>Identifier of the generated file in the blob service.</summary>
    public FileId? FileId { get; private set; }

    /// <summary>Why the report could not be generated.</summary>
    public ReportFailureReason? FailureReason { get; private set; }

    /// <summary>Date and time when the report was requested (UTC).</summary>
    public UtcTimestamp RequestedAt { get; }

    /// <summary>Date and time when the export became ready or failed (UTC).</summary>
    public UtcTimestamp? CompletedAt { get; private set; }

    /// <summary>Whether the report can be downloaded.</summary>
    public bool IsReady => Status is ReportExportStatus.Ready;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private ReportExport()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private ReportExport(
        ReportExportId id,
        PatientId patientId,
        RequesterId requestedBy,
        ReportType type,
        ReportSubjectId? subjectId,
        ReportSource source,
        UtcTimestamp requestedAt)
    {
        Id = id;
        PatientId = patientId;
        RequestedBy = requestedBy;
        Type = type;
        SubjectId = subjectId;
        Source = source;
        RequestedAt = requestedAt;
        Status = ReportExportStatus.Pending;
    }

    /// <summary>
    ///     Registers a new pending export.
    /// </summary>
    public static ReportExport Request(
        Guid id,
        Guid patientId,
        Guid requestedBy,
        ReportType type,
        Guid? subjectId,
        string source,
        DateTimeOffset requestedAt)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ReportException("The specified report type is invalid.");
        }

        if (type is ReportType.MedicalCard && subjectId.HasValue)
        {
            throw new ReportException("A medical card report does not take a subject.");
        }

        if (type is not ReportType.MedicalCard && !subjectId.HasValue)
        {
            throw new ReportException($"A {type} report requires the ID of the record it is generated for.");
        }

        return new ReportExport(
            ReportExportId.Of(id),
            PatientId.Of(patientId),
            RequesterId.Of(requestedBy),
            type,
            subjectId.HasValue ? ReportSubjectId.Of(subjectId.Value) : null,
            ReportSource.Of(source),
            UtcTimestamp.Of(requestedAt));
    }

    /// <summary>
    ///     Marks the report as generated and stored.
    /// </summary>
    public void MarkReady(Guid fileId, DateTimeOffset readyAt)
    {
        var file = ValueObjects.FileId.Of(fileId);

        if (Status is ReportExportStatus.Ready && FileId == file)
        {
            return;
        }

        EnsurePending();

        FileId = file;
        CompletedAt = EnsureNotBeforeRequest(readyAt);
        Status = ReportExportStatus.Ready;
    }

    /// <summary>
    ///     Marks the export as failed.
    /// </summary>
    public void MarkFailed(string reason, DateTimeOffset failedAt)
    {
        if (Status is ReportExportStatus.Failed)
        {
            return;
        }

        EnsurePending();

        FailureReason = ReportFailureReason.Of(reason);
        CompletedAt = EnsureNotBeforeRequest(failedAt);
        Status = ReportExportStatus.Failed;
    }

    private void EnsurePending()
    {
        if (Status is not ReportExportStatus.Pending)
        {
            throw new ReportException(
                $"This export is already {Status.ToString().ToLowerInvariant()} and can no longer change.");
        }
    }

    private UtcTimestamp EnsureNotBeforeRequest(DateTimeOffset value)
    {
        var timestamp = UtcTimestamp.Of(value);

        if (timestamp < RequestedAt)
        {
            throw new ReportException("The completion time cannot be earlier than the time the report was requested.");
        }

        return timestamp;
    }
}