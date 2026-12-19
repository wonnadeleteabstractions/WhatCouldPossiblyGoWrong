using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.DismissNotification;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.DismissNotification;

/// <summary>
///     Handles HTTP requests for <see cref="DismissNotificationEndpoint"/>.
/// </summary>
public static class DismissNotificationHandler
{
    /// <summary>
    ///     Dismisses a notification.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid notificationId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new DismissNotificationCommand(
            currentUserSession.GetRequiredUserId(),
            notificationId);
        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}