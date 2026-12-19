using MassTransit;
using MediatR;
using static WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical.ClinicalNotificationFormat;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Creates an in-app notification for <see cref="EncounterFinishedEvent"/>.
/// </summary>
public sealed class EncounterFinishedEventConsumer(
    ISender sender) : IEventConsumer<EncounterFinishedEvent>
{
    /// <inheritdoc />
    public async Task Consume(ConsumeContext<EncounterFinishedEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Diagnosis"] = message.PrimaryDiagnosisName is null ? "not set" : $"{message.PrimaryDiagnosisName} ({message.PrimaryDiagnosisCode})",
            ["FinishedAt"] = Format(message.FinishedAt)
        };

        var command = new CreateNotificationCommand(
            message.PatientId,
            message.EventId,
            NotificationTypes.ClinicalEncounterFinished,
            data,
            message.OccurredAt,
            nameof(EncounterFinishedEvent));

        await sender.Send(command, context.CancellationToken);
    }
}