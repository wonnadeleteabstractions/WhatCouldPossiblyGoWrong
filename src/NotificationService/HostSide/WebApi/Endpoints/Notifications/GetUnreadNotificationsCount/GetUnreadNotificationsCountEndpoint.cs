using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.GetUnreadNotificationsCount;

/// <summary>
///     Maps the endpoint for getting the unread notifications count.
/// </summary>
public sealed class GetUnreadNotificationsCountEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.UnreadCount, GetUnreadNotificationsCountHandler.Handle)
            .WithName(EndpointName.GetUnreadNotificationsCount)
            .WithTags(EndpointTag.Notifications)
            .Produces<UnreadCountResponse>()
            .RequireAuthorization();
    }
}