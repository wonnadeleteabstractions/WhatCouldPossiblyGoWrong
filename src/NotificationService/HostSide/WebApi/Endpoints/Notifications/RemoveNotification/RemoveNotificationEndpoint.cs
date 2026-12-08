using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.RemoveNotification;

/// <summary>
///     Maps the endpoint for removing notification.
/// </summary>
public sealed class RemoveNotificationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete(Routes.Notification, RemoveNotificationHandler.Handle)
            .WithName(EndpointName.RemoveNotification)
            .WithTags(EndpointTag.Notifications)
            .RequireAuthorization();
    }
}