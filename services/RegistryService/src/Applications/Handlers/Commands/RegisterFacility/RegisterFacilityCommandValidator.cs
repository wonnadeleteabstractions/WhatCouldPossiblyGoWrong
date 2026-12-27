using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Enums;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterFacility;

/// <summary>
///     Validates <see cref="RegisterFacilityCommand"/>.
/// </summary>
public sealed class RegisterFacilityCommandValidator : AbstractValidator<RegisterFacilityCommand>
{
    public RegisterFacilityCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(FacilityName.MaxLength);

        RuleFor(x => x.Type)
            .NotEmpty()
            .IsEnumName(typeof(FacilityType), caseSensitive: false);

        RuleFor(x => x.LicenseNumber)
            .NotEmpty()
            .MaximumLength(LicenseNumber.MaxLength);

        RuleFor(x => x.Address)
            .NotNull()
            .SetValidator(new AddressRequestValidator());

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MaximumLength(RegistryLimits.MaxRawPhoneNumberLength);

        RuleFor(x => x.Email)
            .MaximumLength(Email.MaxLength);
    }
}