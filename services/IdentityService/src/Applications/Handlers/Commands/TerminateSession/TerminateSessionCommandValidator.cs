using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateSession;

/// <summary>
///     Validates <see cref="TerminateSessionCommand"/>.
/// </summary>
public sealed class TerminateSessionCommandValidator : AbstractValidator<TerminateSessionCommand>
{
    public TerminateSessionCommandValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty()
            .MaximumLength(256);
    }
}