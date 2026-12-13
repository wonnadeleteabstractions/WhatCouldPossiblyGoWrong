using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ChangeEmail;

/// <summary>
///     Validates <see cref="ChangeEmailCommand"/>.
/// </summary>
public sealed class ChangeEmailCommandValidator : AbstractValidator<ChangeEmailCommand>
{
    public ChangeEmailCommandValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(320);
    }
}