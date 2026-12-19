using MassTransit;
using MediatR;
using System.Globalization;
using static WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical.ClinicalNotificationFormat;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="VaccinationRecordedEvent"/>.
/// </summary>
public sealed class VaccinationRecordedEventConsumer(
    ISender sender) : IEventConsumer<VaccinationRecordedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<VaccinationRecordedEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Vaccine"] = message.Vaccine,
            ["Dose"] = message.Dose.ToString(CultureInfo.InvariantCulture),
            ["AdministeredAt"] = FormatDate(message.AdministeredAt)
        };

        var command = new CreateNotificationCommand(
            message.PatientId,
            message.EventId,
            NotificationTypes.ClinicalVaccinationRecorded,
            data,
            message.OccurredAt,
            nameof(VaccinationRecordedEvent));

        await sender.Send(command, context.CancellationToken);
    }
}