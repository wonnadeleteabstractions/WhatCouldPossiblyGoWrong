using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkNotificationAsRead;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.MarkNotificationAsRead;

/// <summary>
///     Handles HTTP requests for <see cref="MarkNotificationAsReadEndpoint"/>.
/// </summary>
public static class MarkNotificationAsReadHandler
{
    /// <summary>
    ///     Marks a notification as read.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid notificationId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new MarkNotificationAsReadCommand(
            currentUserSession.GetRequiredUserId(),
            notificationId);
        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}