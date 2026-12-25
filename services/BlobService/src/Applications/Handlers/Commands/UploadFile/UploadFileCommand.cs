using WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.UploadFile;

/// <summary>
///     Command to upload a file. <paramref name="Content"/> must provide exactly <paramref name="Size"/> bytes.
/// </summary>
public sealed record UploadFileCommand(
    string OwnerService,
    string FileName,
    string ContentType,
    long Size,
    Guid UploadedBy,
    Stream Content) : ICommand<StoredFileResponse>;