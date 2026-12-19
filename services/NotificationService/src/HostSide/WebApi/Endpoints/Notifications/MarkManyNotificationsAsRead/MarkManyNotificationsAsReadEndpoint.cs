using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.MarkManyNotificationsAsRead;

/// <summary>
///     Maps the endpoint for marking several notifications as read.
/// </summary>
public sealed class MarkManyNotificationsAsReadEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.MarkManyAsRead, MarkManyNotificationsAsReadHandler.Handle)
            .WithName(EndpointName.MarkManyNotificationsAsRead)
            .WithTags(EndpointTag.Notifications)
            .RequireAuthorization();
    }
}