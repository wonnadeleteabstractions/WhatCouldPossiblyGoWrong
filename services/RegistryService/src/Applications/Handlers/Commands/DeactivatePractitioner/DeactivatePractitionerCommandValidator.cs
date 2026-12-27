using FluentValidation;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.DeactivatePractitioner;

/// <summary>
///     Validates <see cref="DeactivatePractitionerCommand"/>.
/// </summary>
public sealed class DeactivatePractitionerCommandValidator : AbstractValidator<DeactivatePractitionerCommand>
{
    public DeactivatePractitionerCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();
    }
}