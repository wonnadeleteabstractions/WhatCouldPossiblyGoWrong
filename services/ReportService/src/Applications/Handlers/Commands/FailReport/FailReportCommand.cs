using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.FailReport;

/// <summary>
///     Command to mark a pending export as failed once its generation has run out of retries.
/// </summary>
public sealed record FailReportCommand(
    Guid ExportId,
    string Reason) : ICommand;