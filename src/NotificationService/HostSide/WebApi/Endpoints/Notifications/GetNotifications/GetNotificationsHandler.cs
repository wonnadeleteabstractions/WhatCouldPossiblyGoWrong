using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Queries.GetNotifications;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.GetNotifications;

/// <summary>
///     Handles HTTP requests for <see cref="GetNotificationsEndpoint"/>.
/// </summary>
public static class GetNotificationsHandler
{
    /// <summary>
    ///     Returns a page of notifications of the current user.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromQuery] bool unreadOnly,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetNotificationsQuery(
            currentUserSession.GetRequiredUserId(),
            unreadOnly,
            pageNumber ?? 1,
            pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}