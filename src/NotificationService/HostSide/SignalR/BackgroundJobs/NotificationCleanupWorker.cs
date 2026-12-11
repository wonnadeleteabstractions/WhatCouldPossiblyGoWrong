using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.BackgroundJobs;

/// <summary>
///     Periodically removes deleted and expired notifications.
/// </summary>
public sealed class NotificationCleanupWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<BackgroundJobsOptions> backgroundJobsOptions,
    ILogger<NotificationCleanupWorker> logger) : BackgroundService
{
    private readonly BackgroundJobsOptions _backgroundJobsOptions = backgroundJobsOptions.Value;

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_backgroundJobsOptions.CleanupInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await RunAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();

            var cleanup = scope.ServiceProvider.GetRequiredService<NotificationCleanupService>();
            await cleanup.CleanupAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Notification cleanup failed");
        }
    }
}