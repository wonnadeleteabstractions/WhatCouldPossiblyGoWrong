using MassTransit;
using MediatR;
using static WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical.ClinicalNotificationFormat;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="ReferralIssuedEvent"/>.
/// </summary>
public sealed class ReferralIssuedEventConsumer(
    ISender sender) : IEventConsumer<ReferralIssuedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<ReferralIssuedEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Speciality"] = message.Speciality,
            ["ValidUntil"] = FormatDate(message.ValidUntil)
        };

        var command = new CreateNotificationCommand(
            message.PatientId,
            message.EventId,
            NotificationTypes.ClinicalReferralIssued,
            data,
            message.OccurredAt,
            nameof(ReferralIssuedEvent));

        await sender.Send(command, context.CancellationToken);
    }
}