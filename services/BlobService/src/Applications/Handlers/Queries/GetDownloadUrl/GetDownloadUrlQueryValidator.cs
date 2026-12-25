using FluentValidation;
using WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Queries.GetDownloadUrl;

/// <summary>
///     Validates <see cref="GetDownloadUrlQuery"/>.
/// </summary>
public sealed class GetDownloadUrlQueryValidator : AbstractValidator<GetDownloadUrlQuery>
{
    public GetDownloadUrlQueryValidator()
    {
        RuleFor(x => x.FileId)
            .NotEmpty();

        RuleFor(x => x.OwnerService)
            .NotEmpty()
            .MaximumLength(OwnerService.MaxLength);
    }
}