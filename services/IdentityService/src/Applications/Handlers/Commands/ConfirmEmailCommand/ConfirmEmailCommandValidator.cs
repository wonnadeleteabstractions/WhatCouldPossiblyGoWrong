using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ConfirmEmailCommand;

/// <summary>
///     Validates <see cref="ConfirmEmailCommand"/>.
/// </summary>
public sealed class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .MaximumLength(512);
    }
}