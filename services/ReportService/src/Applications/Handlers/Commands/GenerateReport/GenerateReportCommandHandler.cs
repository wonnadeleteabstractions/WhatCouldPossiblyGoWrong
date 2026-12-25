using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.GenerateReport;

/// <summary>
///     Handles <see cref="GenerateReportCommand"/> and publishes <see cref="ReportReadyEvent"/>.
/// </summary>
public sealed class GenerateReportCommandHandler(
    IReportExportService reportExportService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<GenerateReportCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        GenerateReportCommand request,
        CancellationToken cancellationToken)
    {
        var export = await reportExportService.GenerateAsync(
            request.ExportId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        if (export is null || export.Status != nameof(ReportExportStatus.Ready))
        {
            return;
        }

        await eventPublisher.PublishAsync(
            new ReportReadyEvent(
                export.Id,
                export.PatientId,
                export.RequestedBy,
                export.Type,
                export.CompletedAt ?? timeProvider.GetUtcNow()),
            cancellationToken);
    }
}