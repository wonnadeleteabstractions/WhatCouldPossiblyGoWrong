using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Queries.GetUnreadNotificationsCount;

/// <summary>
///     Query to get the number of unread notifications of a user.
/// </summary>
public sealed record GetUnreadNotificationsCountQuery(Guid RecipientUserId) : IQuery<UnreadCountResponse>;