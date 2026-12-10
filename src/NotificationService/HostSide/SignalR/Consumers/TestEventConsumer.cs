using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;
using WhatCouldPossiblyGoWrong.TempService.Contracts.Events;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers;

/// <summary>
///     Creates a notification for <see cref="TestEvent"/>.
/// </summary>
public sealed class TestEventConsumer(ISender sender)
    : IConsumer<TestEvent>, IEventConsumer<TestEvent>
{
    public async Task Consume(ConsumeContext<TestEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>
        {
            ["AppName"] = "HauteCouture",
            ["UserName"] = message.UserName,
            ["Message"] = message.Message,
            ["ActionUrl"] = "https://example.com/notifications",
            ["ActionText"] = "Open"
        };

        var command = new CreateNotificationCommand(
            message.RecipientUserId,
            message.EventId,
            NotificationTypes.TestCatalog,
            data,
            message.OccurredAt,
            nameof(TestEvent),
            message.RecipientEmail);

        await sender.Send(command, context.CancellationToken);
    }
}