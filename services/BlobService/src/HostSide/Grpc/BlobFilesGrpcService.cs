using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.DeleteFile;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.UploadFile;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Queries.GetDownloadUrl;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Grpc;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.BlobService.HostSide.Grpc;

/// <summary>
///     gRPC endpoint for other services to store and serve files.
/// </summary>
public sealed class BlobFilesGrpcService(
    ISender sender) : BlobFiles.BlobFilesBase
{
    /// <inheritdoc />
    public override async Task<UploadFileResponse> UploadFile(
        IAsyncStreamReader<UploadFileRequest> requestStream,
        ServerCallContext context)
    {
        var cancellationToken = context.CancellationToken;

        if (!await requestStream.MoveNext(cancellationToken)
            || requestStream.Current.PayloadCase is not UploadFileRequest.PayloadOneofCase.Metadata)
        {
            throw new BadRequestException("The first message of an upload must carry the file metadata.");
        }

        var metadata = requestStream.Current.Metadata;
        await using var content = new UploadChunkStream(requestStream, metadata.Size);

        var command = new UploadFileCommand(
            metadata.OwnerService,
            metadata.FileName,
            metadata.ContentType,
            metadata.Size,
            ParseId(metadata.UploadedBy, "uploaded_by"),
            content);

        var file = await sender.Send(command, cancellationToken);

        return new UploadFileResponse
        {
            FileId = file.Id.ToString(),
            Size = file.Size,
            UploadedAt = Timestamp.FromDateTimeOffset(file.UploadedAt ?? file.CreatedAt)
        };
    }

    /// <inheritdoc />
    public override async Task<GetDownloadUrlResponse> GetDownloadUrl(
        GetDownloadUrlRequest request,
        ServerCallContext context)
    {
        var query = new GetDownloadUrlQuery(
            ParseId(request.FileId, "file_id"),
            request.OwnerService);

        var link = await sender.Send(query, context.CancellationToken);

        return new GetDownloadUrlResponse
        {
            Url = link.Url,
            ExpiresAt = Timestamp.FromDateTimeOffset(link.ExpiresAt),
            FileName = link.FileName,
            ContentType = link.ContentType,
            Size = link.Size
        };
    }

    /// <inheritdoc />
    public override async Task<DeleteFileResponse> DeleteFile(
        DeleteFileRequest request,
        ServerCallContext context)
    {
        var command = new DeleteFileCommand(
            ParseId(request.FileId, "file_id"),
            request.OwnerService);

        await sender.Send(command, context.CancellationToken);

        return new DeleteFileResponse();
    }

    private static Guid ParseId(string value, string field) =>
        Guid.TryParse(value, out var id)
            ? id
            : throw new BadRequestException($"'{field}' must be a GUID.");
}