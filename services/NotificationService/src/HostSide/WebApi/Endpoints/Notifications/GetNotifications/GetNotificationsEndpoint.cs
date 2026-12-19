using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications.GetNotifications;

/// <summary>
///     Maps the endpoint for getting notifications.
/// </summary>
public sealed class GetNotificationsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Notifications, GetNotificationsHandler.Handle)
            .WithName(EndpointName.GetNotifications)
            .WithTags(EndpointTag.Notifications)
            .Produces<PagedResponse<NotificationResponse>>()
            .RequireAuthorization();
    }
}