using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Emails;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.BackgroundJobs;

/// <summary>
///     Periodically delivers pending emails.
/// </summary>
public sealed class EmailDeliveryWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<BackgroundJobsOptions> backgroundJobsOptions,
    ILogger<EmailDeliveryWorker> logger) : BackgroundService
{
    private readonly BackgroundJobsOptions _backgroundJobsOptions = backgroundJobsOptions.Value;

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        using var timer = new PeriodicTimer(_backgroundJobsOptions.DeliveryPollInterval);

        try
        {
            do
            {
                await RunAsync(stoppingToken);
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            bool processed;

            do
            {
                await using var scope = scopeFactory.CreateAsyncScope();

                var processor = scope.ServiceProvider.GetRequiredService<EmailDeliveryProcessor>();
                processed = await processor.ProcessNextAsync(cancellationToken);
            } while (processed);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Email delivery iteration failed");
        }
    }
}