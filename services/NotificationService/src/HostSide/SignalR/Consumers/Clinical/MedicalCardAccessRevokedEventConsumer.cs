using MassTransit;
using MediatR;
using static WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical.ClinicalNotificationFormat;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="MedicalCardAccessRevokedEvent"/>.
/// </summary>
public sealed class MedicalCardAccessRevokedEventConsumer(
    ISender sender) : IEventConsumer<MedicalCardAccessRevokedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<MedicalCardAccessRevokedEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["RevokedAt"] = Format(message.RevokedAt)
        };

        var command = new CreateNotificationCommand(
            message.DoctorId,
            message.EventId,
            NotificationTypes.ClinicalAccessRevoked,
            data,
            message.OccurredAt,
            nameof(MedicalCardAccessRevokedEvent));

        await sender.Send(command, context.CancellationToken);
    }
}