using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.MarkAllNotificationsAsRead;

/// <summary>
///     Maps the endpoint for marking all notifications as read.
/// </summary>
public sealed class MarkAllNotificationsAsReadEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.MarkAllAsRead, MarkAllNotificationsAsReadHandler.Handle)
            .WithName(EndpointName.MarkAllNotificationsAsRead)
            .WithTags(EndpointTag.Notifications)
            .RequireAuthorization();
    }
}