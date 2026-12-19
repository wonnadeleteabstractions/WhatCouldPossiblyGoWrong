using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="AllergyRecordedEvent"/>.
/// </summary>
public sealed class AllergyRecordedEventConsumer(
    ISender sender) : IEventConsumer<AllergyRecordedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<AllergyRecordedEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Substance"] = message.Substance,
            ["Reaction"] = message.Reaction
        };

        var command = new CreateNotificationCommand(
            message.PatientId,
            message.EventId,
            message.IsCritical ? NotificationTypes.ClinicalCriticalAllergyRecorded : NotificationTypes.ClinicalAllergyRecorded,
            data,
            message.OccurredAt,
            nameof(AllergyRecordedEvent));

        await sender.Send(command, context.CancellationToken);
    }
}