using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Transactions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;

/// <summary>
///     Permanently removes deleted and expired notifications together with their deliveries.
/// </summary>
public sealed class NotificationCleanupService(
    IRepository<Notification, Guid> notificationRepository,
    IRepository<NotificationDelivery, Guid> notificationDeliveryRepository,
    ITransactionalManager transactionalManager,
    TimeProvider timeProvider,
    IOptions<BackgroundJobsOptions> backgroundJobsOptions,
    ILogger<NotificationCleanupService> logger)
{
    private readonly BackgroundJobsOptions _backgroundJobsOptions = backgroundJobsOptions.Value;

    /// <summary>
    ///     Removes all eligible notifications in batches and returns how many were removed.
    /// </summary>
    public async Task<int> CleanupAsync(CancellationToken cancellationToken)
    {
        var currentTime = timeProvider.GetUtcNow();
        var total = 0;
        int removed;

        do
        {
            removed = await RemoveBatchAsync(currentTime, _backgroundJobsOptions.CleanupBatchSize, cancellationToken);
            total += removed;
        }
        // Continue processing while the prev batch removed records.
        while (removed > 0);

        if (total > 0)
        {
            logger.LogInformation("Cleanup removed {Count} notifications", total);
        }

        return total;
    }

    private async Task<int> RemoveBatchAsync(
        DateTimeOffset currentTime,
        int batchSize,
        CancellationToken cancellationToken)
    {
        // Step1: retrieve a batch of removed or expired notifications.
        var eligibleNotifications = await notificationRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(n => n.Status == NotificationStatus.Removed
                || n.ExpiresAt.Value <= currentTime)
            .Take(batchSize)
            .Select(n => n.Id)
            .ToListAsync(cancellationToken);

        if (eligibleNotifications.Count == 0)
        {
            return 0;
        }

        // Step2: extract notification guids.
        var notificationIds = eligibleNotifications
            .Select(id => id.Value)
            .ToList();

        // Step3: find notifications that still have pending deliveries.
        var busyNotifications = await notificationDeliveryRepository
            .Where(d => d.Status == DeliveryStatus.Pending
                && notificationIds.Contains(d.NotificationId.Value))
            .Select(d => d.NotificationId.Value)
            .ToListAsync(cancellationToken);

        // Step4: exclude notifications with pending deliveries.
        var removableNotificationGuids = notificationIds
            .Except(busyNotifications)
            .ToList();

        if (removableNotificationGuids.Count == 0)
        {
            return 0;
        }

        // Step5: restore notification id VO for the deletion query.
        var removableNotificationIds = eligibleNotifications
            .Where(id => removableNotificationGuids.Contains(id.Value))
            .ToList();

        // Step6: delete notifications and associated delivery records.
        var removed = await transactionalManager.StartEffectAsync<int>(async ct =>
        {
            await notificationDeliveryRepository
                .Where(d => removableNotificationGuids.Contains(d.NotificationId.Value))
                .ExecuteDeleteAsync(ct);

            var removed = await notificationRepository
                .Where(n => removableNotificationIds.Contains(n.Id))
                .ExecuteDeleteAsync(ct);

            return removed;

        }, IsolationLevel.ReadCommitted, cancellationToken);

        return removed;
    }
}