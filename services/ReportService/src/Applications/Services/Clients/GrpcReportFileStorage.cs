using Google.Protobuf;
using Grpc.Core;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Grpc;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Clients;

/// <summary>
///     Keeps reports in the blob service.
/// </summary>
public sealed class GrpcReportFileStorage(
    BlobFiles.BlobFilesClient client,
    TimeProvider timeProvider,
    IOptions<BlobServiceOptions> blobServiceOptions) : IReportFileStorage
{
    private const int ChunkSize = 64 * 1024;

    private readonly BlobServiceOptions _options = blobServiceOptions.Value;

    /// <inheritdoc />
    public async Task<Guid> UploadAsync(
        string fileName,
        string contentType,
        ReadOnlyMemory<byte> content,
        Guid uploadedBy,
        CancellationToken cancellationToken)
    {
        using var call = client.UploadFile(
            deadline: Deadline(),
            cancellationToken: cancellationToken);

        try
        {
            await call.RequestStream.WriteAsync(
                new UploadFileRequest
                {
                    Metadata = new UploadFileMetadata
                    {
                        OwnerService = _options.OwnerService,
                        FileName = fileName,
                        ContentType = contentType,
                        Size = content.Length,
                        UploadedBy = uploadedBy.ToString()
                    }
                },
                cancellationToken);

            for (var offset = 0; offset < content.Length; offset += ChunkSize)
            {
                var chunk = content.Slice(offset, Math.Min(ChunkSize, content.Length - offset));

                await call.RequestStream.WriteAsync(
                    new UploadFileRequest { Chunk = ByteString.CopyFrom(chunk.Span) },
                    cancellationToken);
            }

            await call.RequestStream.CompleteAsync();
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            await call.ResponseAsync;
            throw;
        }

        var response = await call.ResponseAsync;

        return Guid.Parse(response.FileId);
    }

    /// <inheritdoc />
    public async Task<string> GetDownloadUrlAsync(
        Guid fileId,
        CancellationToken cancellationToken)
    {
        var request = new GetDownloadUrlRequest
        {
            FileId = fileId.ToString(),
            OwnerService = _options.OwnerService
        };

        try
        {
            var response = await client.GetDownloadUrlAsync(
                request,
                deadline: Deadline(),
                cancellationToken: cancellationToken);

            return response.Url;
        }
        catch (RpcException exception) when (exception.StatusCode is StatusCode.DeadlineExceeded)
        {
            throw new ExternalTimeoutException("The file storage did not respond in time.");
        }
        catch (RpcException exception) when (exception.StatusCode is StatusCode.Unavailable
                                                 or StatusCode.ResourceExhausted
                                                 or StatusCode.Internal
                                                 or StatusCode.Unknown)
        {
            throw new ExternalUnavailableException("The file storage is temporarily unavailable. Please try again later.");
        }
    }

    private DateTime Deadline() =>
        timeProvider.GetUtcNow().Add(_options.RequestTimeout).UtcDateTime;
}