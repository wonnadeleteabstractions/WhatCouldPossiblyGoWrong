using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.MarkNotificationAsRead;

/// <summary>
///     Maps the endpoint for marking a notification as read.
/// </summary>
public sealed class MarkNotificationAsReadEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.MarkAsRead, MarkNotificationAsReadHandler.Handle)
            .WithName(EndpointName.MarkNotificationAsRead)
            .WithTags(EndpointTag.Notifications)
            .RequireAuthorization();
    }
}