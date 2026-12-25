using MassTransit;
using MediatR;
using static WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical.ClinicalNotificationFormat;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Events;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Reports;

/// <summary>
///     Tells the user who requested a PDF report that it is ready (<see cref="ReportReadyEvent"/>).
/// </summary>
public sealed class ReportReadyEventConsumer(
    ISender sender) : IEventConsumer<ReportReadyEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<ReportReadyEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Report"] = DescribeReport(message.ReportType),
            ["ExportId"] = message.ExportId.ToString(),
            ["ReadyAt"] = Format(message.ReadyAt)
        };

        var command = new CreateNotificationCommand(
            message.RequestedBy,
            message.EventId,
            NotificationTypes.ClinicalReportReady,
            data,
            message.OccurredAt,
            nameof(ReportReadyEvent));

        await sender.Send(command, context.CancellationToken);
    }

    private static string DescribeReport(string reportType) => reportType switch
    {
        "MedicalCard" => "medical card",
        "VisitSummary" => "visit summary",
        "Referral" => "referral",
        _ => "report"
    };
}