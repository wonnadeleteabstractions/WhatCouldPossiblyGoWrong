using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="ReferralCancelledEvent"/>.
/// </summary>
public sealed class ReferralCancelledEventConsumer(
    ISender sender) : IEventConsumer<ReferralCancelledEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<ReferralCancelledEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Speciality"] = message.Speciality
        };

        var command = new CreateNotificationCommand(
            message.PatientId,
            message.EventId,
            NotificationTypes.ClinicalReferralCancelled,
            data,
            message.OccurredAt,
            nameof(ReferralCancelledEvent));

        await sender.Send(command, context.CancellationToken);
    }
}