using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.UploadFile;

/// <summary>
///     Handles <see cref="UploadFileCommand"/>.
/// </summary>
public sealed class UploadFileCommandHandler(
    IStoredFileService storedFileService,
    TimeProvider timeProvider) : ICommandHandler<UploadFileCommand, StoredFileResponse>
{
    /// <inheritdoc />
    public async Task<StoredFileResponse> Handle(
        UploadFileCommand request,
        CancellationToken cancellationToken)
    {
        return await storedFileService.UploadAsync(
            request.OwnerService,
            request.FileName,
            request.ContentType,
            request.Size,
            request.UploadedBy,
            request.Content,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}