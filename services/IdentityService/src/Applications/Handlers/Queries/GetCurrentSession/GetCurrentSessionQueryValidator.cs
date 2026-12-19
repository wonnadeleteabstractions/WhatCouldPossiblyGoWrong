using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetCurrentSession;

/// <summary>
///     Validates <see cref="GetCurrentSessionQuery"/>.
/// </summary>
public sealed class GetCurrentSessionQueryValidator : AbstractValidator<GetCurrentSessionQuery>
{
    public GetCurrentSessionQueryValidator()
    {
        RuleFor(x => x.CurrentSessionId)
            .MaximumLength(256)
            .When(x => !string.IsNullOrWhiteSpace(x.CurrentSessionId));
    }
}