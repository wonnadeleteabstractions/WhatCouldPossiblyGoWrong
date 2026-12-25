using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.DeleteFile;

/// <summary>
///     Handles <see cref="DeleteFileCommand"/>.
/// </summary>
public sealed class DeleteFileCommandHandler(
    IStoredFileService storedFileService,
    TimeProvider timeProvider) : ICommandHandler<DeleteFileCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        DeleteFileCommand request,
        CancellationToken cancellationToken)
    {
        await storedFileService.DeleteAsync(
            request.FileId,
            request.OwnerService,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}