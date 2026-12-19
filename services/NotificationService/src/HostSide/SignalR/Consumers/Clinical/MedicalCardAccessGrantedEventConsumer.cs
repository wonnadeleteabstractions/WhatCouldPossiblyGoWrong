using MassTransit;
using MediatR;
using static WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical.ClinicalNotificationFormat;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="MedicalCardAccessGrantedEvent"/>.
/// </summary>
public sealed class MedicalCardAccessGrantedEventConsumer(
    ISender sender) : IEventConsumer<MedicalCardAccessGrantedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<MedicalCardAccessGrantedEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ExpiresAt"] = Format(message.ExpiresAt)
        };

        var command = new CreateNotificationCommand(
            message.DoctorId,
            message.EventId,
            NotificationTypes.ClinicalAccessGranted,
            data,
            message.OccurredAt,
            nameof(MedicalCardAccessGrantedEvent));

        await sender.Send(command, context.CancellationToken);
    }
}