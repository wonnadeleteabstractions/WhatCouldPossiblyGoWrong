using MassTransit;
using MediatR;
using static WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical.ClinicalNotificationFormat;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="MedicalCardEmergencyAccessGrantedEvent"/>.
/// </summary>
public sealed class MedicalCardEmergencyAccessGrantedEventConsumer(
    ISender sender) : IEventConsumer<MedicalCardEmergencyAccessGrantedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<MedicalCardEmergencyAccessGrantedEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Reason"] = message.Reason,
            ["GrantedAt"] = Format(message.GrantedAt),
            ["ExpiresAt"] = Format(message.ExpiresAt)
        };

        var command = new CreateNotificationCommand(
            message.PatientId,
            message.EventId,
            NotificationTypes.ClinicalEmergencyAccess,
            data,
            message.OccurredAt,
            nameof(MedicalCardEmergencyAccessGrantedEvent));

        await sender.Send(command, context.CancellationToken);
    }
}