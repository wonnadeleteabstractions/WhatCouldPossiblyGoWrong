using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;
using WhatCouldPossiblyGoWrong.Shared.BlobStorage.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.BlobStorage.Options;

namespace WhatCouldPossiblyGoWrong.Shared.BlobStorage.Registration;

/// <summary>
///     Registers blob storage services.
/// </summary>
public static class BlobStorageRegistrar
{
    /// <summary>
    ///     Adds blob storage.
    /// </summary>
    public static IServiceCollection AddBlobStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = configuration
            .GetSection(BlobStorageOptions.SectionName)
            .Get<BlobStorageOptions>()
            ?? throw new InvalidOperationException(
                $"Section '{BlobStorageOptions.SectionName}' is not configured.");

        if (options.MaxInMemoryDownloadBytes <= 0)
        {
            throw new InvalidOperationException(
                $"Section '{BlobStorageOptions.SectionName}': {nameof(BlobStorageOptions.MaxInMemoryDownloadBytes)} must be positive.");
        }

        services
            .AddSingleton(Microsoft.Extensions.Options.Options.Create(options))
            .AddSingleton(_ => new MinioClient()
                .WithEndpoint(options.Endpoint)
                .WithCredentials(options.AccessKey, options.SecretKey)
                .WithSSL(options.UseSsl)
                .Build())
            .AddSingleton<IBlobStorage, S3BlobStorage>();

        return services;
    }
}