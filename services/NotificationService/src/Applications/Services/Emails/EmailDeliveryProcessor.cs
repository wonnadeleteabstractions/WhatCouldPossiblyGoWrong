using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Data;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Emails;

/// <summary>
///     Sends the next pending email delivery.
/// </summary>
public sealed class EmailDeliveryProcessor(
    IRepository<Notification, Guid> notificationRepository,
    IRepository<NotificationDelivery, Guid> notificationDeliveryRepository,
    ITransactionalManager transactionalManager,
    IEmailNotifier emailNotifier,
    TimeProvider timeProvider,
    IOptions<BackgroundJobsOptions> backgroundJobsOptions,
    ILogger<EmailDeliveryProcessor> logger)
{
    private readonly BackgroundJobsOptions _backgroundJobsOptions = backgroundJobsOptions.Value;

    /// <summary>
    ///     Processes one due delivery. Returns false when there is nothing to do.
    /// </summary>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
    {
        var currentTime = timeProvider.GetUtcNow();
        var baseDelaySeconds = _backgroundJobsOptions.DeliveryRetryBaseDelay.TotalSeconds;

        var result = await transactionalManager.StartEffectAsync<bool>(async ct =>
        {
            // Step1: claim the next eligible pending delivery (the row stays locked until the transaction ends).
            var claimedIds = await notificationDeliveryRepository.SqlQueryAsync<Guid>($"""
                SELECT "Id" AS "Value" FROM "NotificationDeliveries"
                WHERE "Status" = 'Pending'
                AND "Channel" = 'Email'
                AND ("LastAttemptedAt" IS NULL
                    OR "LastAttemptedAt" + make_interval(secs => {baseDelaySeconds} * power(2, "AttemptCount" - 1)) <= {currentTime})
                ORDER BY "CreatedAt"
                LIMIT 1
                FOR UPDATE SKIP LOCKED
                """, ct);

            if (claimedIds.Count == 0)
            {
                return false;
            }

            var deliveryId = NotificationDeliveryId.Of(claimedIds[0]);

            var notificationDelivery = await notificationDeliveryRepository
                .AsQueryable()
                .AsTracking()
                .SingleAsync(d => d.Id == deliveryId, ct);

            var notificationsId = notificationDelivery.NotificationId;

            // Step2: retrieve the notification data required to build the email.
            var source = await notificationRepository
                .AsQueryable()
                .AsNoTracking()
                .Where(n => n.Id == notificationsId)
                .Select(n => new EmailSource(n.TemplateKey.Value, n.Data))
                .FirstOrDefaultAsync(ct);

            if (source is null)
            {
                notificationDelivery.RecordFailure(timeProvider.GetUtcNow(), "Notification was not found.");
            }
            else
            {
                await SendAsync(notificationDelivery, source, ct);
            }

            return true;

        }, IsolationLevel.ReadCommitted, cancellationToken);

        return result;
    }

    private async Task SendAsync(
        NotificationDelivery notificationDelivery,
        EmailSource emailSource,
        CancellationToken cancellationToken)
    {
        try
        {
            var messageId = await emailNotifier.SendAsync(
                notificationDelivery.DestinationAddress!.Value.Value,
                emailSource.TemplateKey,
                emailSource.Data,
                cancellationToken);
            var currentTime = timeProvider.GetUtcNow();

            notificationDelivery.MarkAsDelivered(currentTime, messageId);

            logger.LogInformation(
                "Email delivery {DeliveryId} sent on attempt {Attempt}",
                notificationDelivery.Id, notificationDelivery.AttemptCount);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            var currentTime = timeProvider.GetUtcNow();
            notificationDelivery.RecordFailure(currentTime, Truncate(exception.Message));

            if (notificationDelivery.Status is DeliveryStatus.Failed)
            {
                logger.LogError(exception,
                    "Email delivery {DeliveryId} failed permanently after {Attempts} attempts",
                    notificationDelivery.Id, notificationDelivery.AttemptCount);
            }
            else
            {
                logger.LogWarning(exception,
                    "Email delivery {DeliveryId} failed on attempt {Attempt}, will retry",
                    notificationDelivery.Id, notificationDelivery.AttemptCount);
            }
        }
    }

    private static string Truncate(string message) =>
        message.Length <= DeliveryErrorMessage.MaxLength
            ? message
            : message[..DeliveryErrorMessage.MaxLength];

    private sealed record EmailSource(
        string TemplateKey,
        IReadOnlyDictionary<string, string> Data);
}