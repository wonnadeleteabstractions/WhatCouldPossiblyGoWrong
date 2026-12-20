using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;
using System.Collections.Concurrent;
using System.IO.Pipelines;
using WhatCouldPossiblyGoWrong.Shared.BlobStorage.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.BlobStorage.Options;

namespace WhatCouldPossiblyGoWrong.Shared.BlobStorage;

/// <summary>
///     Default implementation of <see cref="IBlobStorage"/> over S3-compatible storage.
/// </summary>
public sealed class S3BlobStorage(
    IMinioClient minioClient,
    IOptions<BlobStorageOptions> blobStorageOptions,
    ILogger<S3BlobStorage> logger) : IBlobStorage
{
    private static readonly ConcurrentDictionary<string, byte> KnownBuckets = [];
    private readonly BlobStorageOptions _blobStorageOptions = blobStorageOptions.Value;

    /// <inheritdoc />
    public async Task UploadAsync(
        string bucketName,
        string objectKey,
        Stream payload,
        long? size,
        string contentType,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(objectKey);
        ArgumentNullException.ThrowIfNull(payload);

        await EnsureBucketExistsAsync(bucketName, cancellationToken);

        if (size is null && !payload.CanSeek)
        {
            throw new ArgumentException(
                "Payload stream must be seekable when its size is not provided.", nameof(payload));
        }

        var objectSize = size ?? payload.Length - payload.Position;

        var putObjectArgs = new PutObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectKey)
            .WithStreamData(payload)
            .WithObjectSize(objectSize)
            .WithContentType(contentType);

        await minioClient.PutObjectAsync(putObjectArgs, cancellationToken);

        logger.LogInformation(
            "Object {ObjectKey} with {Size} bytes uploaded to bucket '{BucketName}'",
            objectKey, objectSize, bucketName);
    }

    /// <inheritdoc />
    public async Task<MemoryStream> DownloadAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken)
    {
        var metadata = await GetMetadataAsync(bucketName, objectKey, cancellationToken)
            ?? throw new InvalidOperationException($"Object '{objectKey}' was not found in bucket '{bucketName}'.");

        if (metadata.Size > _blobStorageOptions.MaxInMemoryDownloadBytes)
        {
            throw new InvalidOperationException(
                $"Object '{objectKey}' is {metadata.Size} bytes, which exceeds the in-memory limit " +
                $"of {_blobStorageOptions.MaxInMemoryDownloadBytes} bytes. Use {nameof(OpenReadAsync)} instead.");
        }

        var buffer = new MemoryStream(capacity: (int)metadata.Size);

        var args = new GetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectKey)
            .WithCallbackStream(async (stream, ct) => await stream.CopyToAsync(buffer, ct));

        try
        {
            await minioClient.GetObjectAsync(args, cancellationToken);
        }
        catch (Exception ex) when (IsNotFound(ex))
        {
            await buffer.DisposeAsync();
            throw new InvalidOperationException($"Object '{objectKey}' in bucket '{bucketName}' no longer exists.");
        }

        buffer.Position = 0;
        return buffer;
    }

    /// <inheritdoc />
    public async Task<Stream> OpenReadAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken)
    {
        _ = await GetMetadataAsync(bucketName, objectKey, cancellationToken)
            ?? throw new InvalidOperationException($"Object '{objectKey}' was not found in bucket '{bucketName}'.");

        var pipe = new Pipe();
        _ = PumpObjectAsync(pipe.Writer, bucketName, objectKey);

        return pipe.Reader.AsStream();
    }

    /// <inheritdoc />
    public async Task<BlobMetadata?> GetMetadataAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken)
    {
        var args = new StatObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectKey);

        try
        {
            var stat = await minioClient.StatObjectAsync(args, cancellationToken);

            return new BlobMetadata(
                stat.Size,
                stat.ContentType,
                stat.ETag,
                new DateTimeOffset(DateTime.SpecifyKind(stat.LastModified, DateTimeKind.Utc)));
        }
        catch (Exception ex) when (IsNotFound(ex))
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async Task DeleteAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken)
    {
        var args = new RemoveObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectKey);

        try
        {
            await minioClient.RemoveObjectAsync(args, cancellationToken);

            logger.LogInformation(
                "Object '{ObjectKey}' removed from bucket '{BucketName}'",
                objectKey, bucketName);
        }
        catch (Exception ex) when (IsNotFound(ex))
        {
        }
    }

    private async Task PumpObjectAsync(
        PipeWriter pipeWriter,
        string bucketName,
        string objectKey)
    {
        try
        {
            var args = new GetObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectKey)
                .WithCallbackStream(async (stream, ct) => await stream.CopyToAsync(pipeWriter, ct));

            await minioClient.GetObjectAsync(args);
            await pipeWriter.CompleteAsync();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex,
                "Streaming object '{ObjectKey}' from bucket '{BucketName}' failed",
                objectKey, bucketName);

            // The reader will get this exception on its next Read.
            await pipeWriter.CompleteAsync(IsNotFound(ex) 
                ? new InvalidOperationException($"Object '{objectKey}' was not found in bucket '{bucketName}'.")
                : ex);
        }
    }

    private async Task EnsureBucketExistsAsync(
        string bucketName,
        CancellationToken cancellationToken)
    {
        if (KnownBuckets.ContainsKey(bucketName))
        {
            return;
        }

        try
        {
            var existsArgs = new BucketExistsArgs()
                .WithBucket(bucketName);

            if (!await minioClient.BucketExistsAsync(existsArgs, cancellationToken))
            {
                try
                {
                    var makeArgs = new MakeBucketArgs().WithBucket(bucketName);
                    await minioClient.MakeBucketAsync(makeArgs, cancellationToken);

                    logger.LogInformation("Bucket '{BucketName}' created", bucketName);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Another instance may have created it concurrently.
                    var existsNow = await minioClient.BucketExistsAsync(existsArgs, cancellationToken);

                    if (!existsNow)
                    {
                        throw;
                    }
                }
            }

            KnownBuckets.TryAdd(bucketName, 0);

        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to ensure bucket '{bucketName}' exists.", ex);
        }
    }

    private static bool IsNotFound(Exception ex) => 
        ex is ObjectNotFoundException or BucketNotFoundException;
}