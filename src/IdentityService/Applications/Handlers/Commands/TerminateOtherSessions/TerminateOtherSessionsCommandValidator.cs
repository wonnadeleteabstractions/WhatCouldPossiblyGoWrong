using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateOtherSessions;

/// <summary>
///     Validates <see cref="TerminateOtherSessionsCommand"/>.
/// </summary>
public sealed class TerminateOtherSessionsCommandValidator : AbstractValidator<TerminateOtherSessionsCommand>
{
    public TerminateOtherSessionsCommandValidator()
    {
        RuleFor(x => x.CurrentSessionId)
            .MaximumLength(256)
            .When(x => !string.IsNullOrWhiteSpace(x.CurrentSessionId));
    }
}