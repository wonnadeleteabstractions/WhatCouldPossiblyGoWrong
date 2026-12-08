using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Queries.GetNotifications;

/// <summary>
///     Query to get a page of notifications of a user.
/// </summary>
public sealed record GetNotificationsQuery(
    Guid RecipientUserId,
    bool UnreadOnly,
    int PageNumber,
    int PageSize) : PagedQuery<PagedResponse<NotificationResponse>>(PageNumber, PageSize);