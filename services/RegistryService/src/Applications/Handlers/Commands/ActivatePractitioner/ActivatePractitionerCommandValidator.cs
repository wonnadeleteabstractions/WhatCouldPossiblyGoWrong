using FluentValidation;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ActivatePractitioner;

/// <summary>
///     Validates <see cref="ActivatePractitionerCommand"/>.
/// </summary>
public sealed class ActivatePractitionerCommandValidator : AbstractValidator<ActivatePractitionerCommand>
{
    public ActivatePractitionerCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();
    }
}