using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.AddSpeciality;

/// <summary>
///     Validates <see cref="AddSpecialityCommand"/>.
/// </summary>
public sealed class AddSpecialityCommandValidator : AbstractValidator<AddSpecialityCommand>
{
    public AddSpecialityCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();

        RuleFor(x => x.Speciality)
            .NotEmpty()
            .MaximumLength(Speciality.MaxLength);
    }
}