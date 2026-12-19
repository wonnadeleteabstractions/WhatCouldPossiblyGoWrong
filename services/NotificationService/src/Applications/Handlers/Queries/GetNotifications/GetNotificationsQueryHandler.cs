using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Queries.GetNotifications;

/// <summary>
///     Handles <see cref="GetNotificationsQuery"/>.
/// </summary>
public sealed class GetNotificationsQueryHandler(
    INotificationService notificationService)
    : IQueryHandler<GetNotificationsQuery, PagedResponse<NotificationResponse>>
{
    /// <inheritdoc />
    public async Task<PagedResponse<NotificationResponse>> Handle(
        GetNotificationsQuery request,
        CancellationToken cancellationToken)
    {
        return await notificationService.GetPageAsync(
            request.RecipientUserId,
            request.UnreadOnly,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}