using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ReportService.Contracts.Events;

/// <summary>
///     Published after a report is requested; ReportService itself consumes it and renders the PDF
///     in the background, so the HTTP request does not wait for the rendering.
/// </summary>
public sealed record GenerateReportEvent(
    Guid ExportId,
    DateTimeOffset RequestedAt) : EventBase(RequestedAt);