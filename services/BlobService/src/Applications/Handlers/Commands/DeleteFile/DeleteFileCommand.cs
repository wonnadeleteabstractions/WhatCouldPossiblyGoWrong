using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.DeleteFile;

/// <summary>
///     Command to delete a file of the owner service.
/// </summary>
public sealed record DeleteFileCommand(
    Guid FileId,
    string OwnerService) : ICommand;