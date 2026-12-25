using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.RequestReport;

/// <summary>
///     Handles <see cref="RequestReportCommand"/> and publishes <see cref="GenerateReportEvent"/>.
/// </summary>
public sealed class RequestReportCommandHandler(
    IReportExportService reportExportService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<RequestReportCommand, ReportExportAcceptedResponse>
{
    /// <inheritdoc />
    public async Task<ReportExportAcceptedResponse> Handle(
        RequestReportCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var export = await reportExportService.RequestAsync(
            request.PatientId,
            request.RequesterId,
            Enum.Parse<ReportType>(request.Type, ignoreCase: true),
            request.SubjectId,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new GenerateReportEvent(export.Id, export.RequestedAt),
            cancellationToken);

        return new ReportExportAcceptedResponse(export.Id);
    }
}