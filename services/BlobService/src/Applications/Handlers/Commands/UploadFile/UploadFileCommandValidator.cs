using FluentValidation;
using WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Commands.UploadFile;

/// <summary>
///     Validates <see cref="UploadFileCommand"/>.
/// </summary>
public sealed class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
{
    public UploadFileCommandValidator()
    {
        RuleFor(x => x.OwnerService)
            .NotEmpty()
            .MaximumLength(OwnerService.MaxLength);

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(FileName.MaxLength);

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .MaximumLength(ContentType.MaxLength);

        RuleFor(x => x.Size)
            .InclusiveBetween(FileSize.MinValue, FileSize.MaxValue);

        RuleFor(x => x.UploadedBy)
            .NotEmpty();

        RuleFor(x => x.Content)
            .NotNull();
    }
}