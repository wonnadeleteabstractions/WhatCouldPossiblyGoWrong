using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkManyNotificationsAsRead;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.MarkManyNotificationsAsRead;

/// <summary>
///     Handles HTTP requests for <see cref="MarkManyNotificationsAsReadEndpoint"/>.
/// </summary>
public static class MarkManyNotificationsAsReadHandler
{
    /// <summary>
    ///     Marks several notifications as read.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] MarkManyNotificationsAsReadRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new MarkManyNotificationsAsReadCommand(
            currentUserSession.GetRequiredUserId(),
            request.NotificationIds);
        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}