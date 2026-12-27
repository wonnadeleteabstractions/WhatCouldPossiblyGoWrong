using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterPractitioner;

/// <summary>
///     Validates <see cref="RegisterPractitionerCommand"/>.
/// </summary>
public sealed class RegisterPractitionerCommandValidator : AbstractValidator<RegisterPractitionerCommand>
{
    public RegisterPractitionerCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(FirstName.MaxLength);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(LastName.MaxLength);

        RuleFor(x => x.Profession)
            .NotEmpty()
            .IsEnumName(typeof(Profession), caseSensitive: false);

        RuleFor(x => x.LicenseNumber)
            .NotEmpty()
            .MaximumLength(LicenseNumber.MaxLength);

        RuleFor(x => x.Specialities)
            .NotNull();

        RuleForEach(x => x.Specialities)
            .NotEmpty()
            .MaximumLength(Speciality.MaxLength);
    }
}