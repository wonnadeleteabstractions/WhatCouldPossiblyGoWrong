using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserSessions;

/// <summary>
///     Validates <see cref="GetUserSessionsQuery"/>.
/// </summary>
public sealed class GetUserSessionsQueryValidator : AbstractValidator<GetUserSessionsQuery>
{
    public GetUserSessionsQueryValidator()
    {
        RuleFor(x => x.CurrentSessionId)
            .MaximumLength(256)
            .When(x => !string.IsNullOrWhiteSpace(x.CurrentSessionId));
    }
}