using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RemoveSpeciality;

/// <summary>
///     Validates <see cref="RemoveSpecialityCommand"/>.
/// </summary>
public sealed class RemoveSpecialityCommandValidator : AbstractValidator<RemoveSpecialityCommand>
{
    public RemoveSpecialityCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();

        RuleFor(x => x.Speciality)
            .NotEmpty()
            .MaximumLength(Speciality.MaxLength);
    }
}