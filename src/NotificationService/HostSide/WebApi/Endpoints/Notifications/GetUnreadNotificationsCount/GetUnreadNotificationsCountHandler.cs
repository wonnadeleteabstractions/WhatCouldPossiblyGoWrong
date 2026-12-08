using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Queries.GetUnreadNotificationsCount;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.GetUnreadNotificationsCount;

/// <summary>
///     Handles HTTP requests for <see cref="GetUnreadNotificationsCountEndpoint"/>.
/// </summary>
public static class GetUnreadNotificationsCountHandler
{
    /// <summary>
    ///     Returns the number of unread notifications of the current user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetUnreadNotificationsCountQuery(currentUserSession.GetRequiredUserId());
        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}