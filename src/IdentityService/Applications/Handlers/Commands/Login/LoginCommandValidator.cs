using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.Login;

/// <summary>
///     Validates <see cref="LoginCommand"/>.
/// </summary>
public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(320);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(128);

        RuleFor(x => x.OtpCode)
            .Length(6)
            .Matches("^[0-9]+$")
            .When(x => !string.IsNullOrWhiteSpace(x.OtpCode));
    }
}