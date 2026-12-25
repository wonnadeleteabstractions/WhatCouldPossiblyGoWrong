using Grpc.Core;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.StaticService.Contracts.Grpc;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Clients;

/// <summary>
///     Loads document templates from the static service and caches them in memory.
/// </summary>
public sealed class GrpcDocumentTemplateProvider(
    StaticFiles.StaticFilesClient client,
    IMemoryCache cache,
    TimeProvider timeProvider,
    IOptions<StaticServiceOptions> staticServiceOptions,
    IOptions<ReportOptions> reportOptions,
    ILogger<GrpcDocumentTemplateProvider> logger) : IDocumentTemplateProvider
{
    private readonly StaticServiceOptions _staticService = staticServiceOptions.Value;
    private readonly string _collection = reportOptions.Value.TemplatesCollection;

    /// <inheritdoc />
    public async ValueTask<byte[]> GetAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var key = $"document-template:{_collection}/{name}";
        var fallbackKey = $"{key}:last-known-good";

        if (cache.TryGetValue(key, out byte[]? cached) && cached is not null)
        {
            return cached;
        }

        var request = new GetFileRequest
        {
            Collection = _collection,
            Name = name
        };

        try
        {
            var response = await client.GetFileAsync(
                request,
                deadline: timeProvider.GetUtcNow().Add(_staticService.RequestTimeout).UtcDateTime,
                cancellationToken: cancellationToken);

            var content = response.Content.ToByteArray();

            cache.Set(key, content, _staticService.CacheDuration);
            cache.Set(fallbackKey, content, new MemoryCacheEntryOptions { Priority = CacheItemPriority.NeverRemove });

            return content;
        }
        catch (RpcException exception) when (IsUnreachable(exception.StatusCode)
                                             && cache.TryGetValue(fallbackKey, out byte[]? fallback)
                                             && fallback is not null)
        {
            logger.LogWarning(exception,
                "Static service is unreachable ({StatusCode}), using the last loaded copy of template {Collection}/{Name}",
                exception.StatusCode, _collection, name);

            return fallback;
        }
    }

    private static bool IsUnreachable(StatusCode statusCode) =>
        statusCode is StatusCode.Unavailable
            or StatusCode.DeadlineExceeded
            or StatusCode.ResourceExhausted
            or StatusCode.Internal
            or StatusCode.Unknown;
}