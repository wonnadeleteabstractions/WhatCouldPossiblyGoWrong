using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ReportService.Contracts.Events;

/// <summary>
///     Published after a requested PDF report is generated and stored.
/// </summary>
public sealed record ReportReadyEvent(
    Guid ExportId,
    Guid PatientId,
    Guid RequestedBy,
    string ReportType,
    DateTimeOffset ReadyAt) : EventBase(ReadyAt);