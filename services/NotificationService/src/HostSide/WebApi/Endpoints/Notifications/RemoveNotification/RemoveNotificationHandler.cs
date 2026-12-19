using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.RemoveNotification;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.RemoveNotification;

/// <summary>
///     Handles HTTP requests for <see cref="RemoveNotificationEndpoint"/>.
/// </summary>
public class RemoveNotificationHandler
{
    /// <summary>
    ///    Removes notification.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid notificationId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RemoveNotificationCommand(
            currentUserSession.GetRequiredUserId(),
            notificationId);
        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}