using FluentValidation;
using WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.DeleteFile;

/// <summary>
///     Validates <see cref="DeleteFileCommand"/>.
/// </summary>
public sealed class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
{
    public DeleteFileCommandValidator()
    {
        RuleFor(x => x.FileId)
            .NotEmpty();

        RuleFor(x => x.OwnerService)
            .NotEmpty()
            .MaximumLength(OwnerService.MaxLength);
    }
}