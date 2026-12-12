using Grpc.Core;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.StaticService.Contracts.Grpc;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services;

/// <summary>
///     Reads text files from the static service.
/// </summary>
public sealed class StaticFileClient(
    StaticFiles.StaticFilesClient client,
    TimeProvider timeProvider,
    IOptions<StaticServiceOptions> options)
{
    public async Task<string> GetTextAsync(
        string collection,
        string name,
        CancellationToken cancellationToken)
    {
        var deadline = timeProvider
            .GetUtcNow()
            .Add(options.Value.RequestTimeout)
            .UtcDateTime;

        try
        {
            var request = new GetFileRequest
            {
                Collection = collection,
                Name = name
            };

            var response = await client.GetFileAsync(
                request,
                deadline: deadline,
                cancellationToken: cancellationToken);

            return response.Content.ToStringUtf8().TrimStart('\uFEFF');
        }
        catch (RpcException exception) when (exception.StatusCode is StatusCode.NotFound)
        {
            throw new InvalidOperationException(
                $"Static file '{collection}/{name}' was not found.", exception);
        }
    }
}