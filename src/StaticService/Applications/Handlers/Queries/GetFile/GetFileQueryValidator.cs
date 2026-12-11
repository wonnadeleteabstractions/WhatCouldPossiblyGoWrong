using FluentValidation;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services;

namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Handlers.Queries.GetFile;

/// <summary>
///     Validates <see cref="GetFileQuery"/>.
/// </summary>
public sealed class GetFileQueryValidator : AbstractValidator<GetFileQuery>
{
    private const string SegmentMessage =
        "Only letters, digits, '-', '_' and '.' are allowed, and the value cannot start with '.'.";

    public GetFileQueryValidator()
    {
        RuleFor(x => x.Collection)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(StaticFilePathRules.MaxCollectionLength)
            .Must(StaticFilePathRules.IsSafeSegment)
            .WithMessage(SegmentMessage);

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(StaticFilePathRules.MaxNameLength)
            .Must(StaticFilePathRules.IsSafeSegment)
            .WithMessage(SegmentMessage);
    }
}