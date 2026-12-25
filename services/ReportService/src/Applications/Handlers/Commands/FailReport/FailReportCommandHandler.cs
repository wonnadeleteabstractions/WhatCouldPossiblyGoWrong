using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.FailReport;

/// <summary>
///     Handles <see cref="FailReportCommand"/>.
/// </summary>
public sealed class FailReportCommandHandler(
    IReportExportService reportExportService,
    TimeProvider timeProvider) : ICommandHandler<FailReportCommand>
{
    /// <inheritdoc />
    public Task Handle(
        FailReportCommand request,
        CancellationToken cancellationToken) =>
        reportExportService.FailAsync(
            request.ExportId,
            request.Reason,
            timeProvider.GetUtcNow(),
            cancellationToken);
}