using Google.Protobuf;
using Grpc.Core;
using MediatR;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Handlers.Queries.GetFile;
using WhatCouldPossiblyGoWrong.StaticService.Contracts.Grpc;

namespace WhatCouldPossiblyGoWrong.StaticService.HostSide.Grpc;

/// <summary>
///     gRPC endpoint that serves static files.
/// </summary>
public sealed class StaticFilesGrpcService(
    ISender sender) : StaticFiles.StaticFilesBase
{
    /// <inheritdoc />
    public override async Task<GetFileResponse> GetFile(
        GetFileRequest request,
        ServerCallContext context)
    {
        var query = new GetFileQuery(request.Collection, request.Name);

        var file = await sender.Send(
            query,
            context.CancellationToken);

        return new GetFileResponse
        {
            Content = ByteString.CopyFrom(file.Content),
            ContentType = file.ContentType
        };
    }
}