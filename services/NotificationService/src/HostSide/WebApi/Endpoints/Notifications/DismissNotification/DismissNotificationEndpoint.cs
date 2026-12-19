using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.DismissNotification;

/// <summary>
///     Maps the endpoint for dismissing a notification.
/// </summary>
public sealed class DismissNotificationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Dismiss, DismissNotificationHandler.Handle)
            .WithName(EndpointName.DismissNotification)
            .WithTags(EndpointTag.Notifications)
            .RequireAuthorization();
    }
}