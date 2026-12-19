using Grpc.Core;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services;

/// <summary>
///     Caches content loaded from the static service and serves a stale copy when the service is unavailable.
/// </summary>
public sealed class StaticContentCache(
    IMemoryCache cache,
    TimeProvider timeProvider,
    IOptions<StaticServiceOptions> options,
    ILogger<StaticContentCache> logger)
{
    private static readonly TimeSpan StaleRetention = TimeSpan.FromDays(1);
    private static readonly TimeSpan FailureBackoff = TimeSpan.FromSeconds(30);

    public async ValueTask<T> GetOrLoadAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> load,
        CancellationToken cancellationToken)
        where T : class
    {
        var currentTime = timeProvider.GetUtcNow();

        cache.TryGetValue(key, out Entry<T>? cached);

        if (cached is not null && currentTime < cached.ExpiresAt)
        {
            return cached.Value;
        }

        try
        {
            var value = await load(cancellationToken);
            cache.Set(key, new Entry<T>(value, currentTime + options.Value.CacheDuration), StaleRetention);

            return value;
        }
        catch (RpcException exception) when (cached is not null
            && exception.StatusCode is StatusCode.Unavailable or StatusCode.DeadlineExceeded)
        {
            logger.LogWarning(exception,
                "Static service is unavailable, using a stale copy of {Key}", key);

            cache.Set(key, cached! with { ExpiresAt = currentTime + FailureBackoff }, StaleRetention);
            return cached!.Value;
        }
    }

    private sealed record Entry<T>(T Value, DateTimeOffset ExpiresAt);
}