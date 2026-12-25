using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.GenerateReport;

/// <summary>
///     Command to render and store the report of a pending export.
/// </summary>
public sealed record GenerateReportCommand(
    Guid ExportId) : ICommand;