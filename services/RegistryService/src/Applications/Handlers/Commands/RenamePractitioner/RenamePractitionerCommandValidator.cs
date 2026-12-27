using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenamePractitioner;

/// <summary>
///     Validates <see cref="RenamePractitionerCommand"/>.
/// </summary>
public sealed class RenamePractitionerCommandValidator : AbstractValidator<RenamePractitionerCommand>
{
    public RenamePractitionerCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(FirstName.MaxLength);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(LastName.MaxLength);
    }
}