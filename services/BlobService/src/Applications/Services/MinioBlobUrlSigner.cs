using System.Text;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.Shared.BlobStorage.Options;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Services;

/// <summary>
///     Signs download URLs with the S3 (MinIO) credentials.
/// </summary>
public sealed class MinioBlobUrlSigner : IBlobUrlSigner, IDisposable
{
    private readonly IMinioClient _signingClient;

    public MinioBlobUrlSigner(
        IOptions<BlobStorageOptions> blobStorageOptions,
        IOptions<BlobServiceOptions> blobServiceOptions)
    {
        var storage = blobStorageOptions.Value;
        var service = blobServiceOptions.Value;
        var usePublicEndpoint = !string.IsNullOrWhiteSpace(service.PublicEndpoint);

        _signingClient = new MinioClient()
            .WithEndpoint(usePublicEndpoint ? service.PublicEndpoint : storage.Endpoint)
            .WithCredentials(storage.AccessKey, storage.SecretKey)
            .WithSSL(usePublicEndpoint ? service.PublicUseSsl : storage.UseSsl)
            .WithRegion(service.Region)
            .Build();
    }

    /// <inheritdoc />
    public async Task<string> SignDownloadAsync(
        string bucketName,
        string objectKey,
        string fileName,
        TimeSpan lifetime,
        CancellationToken cancellationToken)
    {
        var args = new PresignedGetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectKey)
            .WithExpiry((int)lifetime.TotalSeconds)
            .WithHeaders(new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["response-content-disposition"] = BuildContentDisposition(fileName)
            });

        return await _signingClient.PresignedGetObjectAsync(args);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_signingClient is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    /// <summary>
    ///     Builds an "attachment" disposition with an ASCII fallback and an RFC 5987 UTF-8 file name.
    /// </summary>
    private static string BuildContentDisposition(string fileName)
    {
        var fallback = new StringBuilder(fileName.Length);

        foreach (var character in fileName)
        {
            fallback.Append(char.IsAscii(character) && !char.IsControl(character) && character is not ('"' or '\\')
                ? character
                : '_');
        }

        return $"attachment; filename=\"{fallback}\"; filename*=UTF-8''{Uri.EscapeDataString(fileName)}";
    }
}