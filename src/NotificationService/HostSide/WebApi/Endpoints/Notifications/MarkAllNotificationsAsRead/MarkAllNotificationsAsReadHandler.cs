using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkAllNotificationsAsRead;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.MarkAllNotificationsAsRead;

/// <summary>
///     Handles HTTP requests for <see cref="MarkAllNotificationsAsReadEndpoint"/>.
/// </summary>
public static class MarkAllNotificationsAsReadHandler
{
    /// <summary>
    ///     Marks all notifications of the current user as read.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new MarkAllNotificationsAsReadCommand(currentUserSession.GetRequiredUserId());
        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}