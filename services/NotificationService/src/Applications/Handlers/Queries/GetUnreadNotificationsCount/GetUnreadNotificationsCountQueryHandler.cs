using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Queries.GetUnreadNotificationsCount;

/// <summary>
///     Handles <see cref="GetUnreadNotificationsCountQuery"/>.
/// </summary>
public sealed class GetUnreadNotificationsCountQueryHandler(
    INotificationService notificationService)
    : IQueryHandler<GetUnreadNotificationsCountQuery, UnreadCountResponse>
{
    /// <inheritdoc />
    public async Task<UnreadCountResponse> Handle(
        GetUnreadNotificationsCountQuery request,
        CancellationToken cancellationToken)
    {
        return await notificationService.GetUnreadCountAsync(
            request.RecipientUserId,
            cancellationToken);
    }
}