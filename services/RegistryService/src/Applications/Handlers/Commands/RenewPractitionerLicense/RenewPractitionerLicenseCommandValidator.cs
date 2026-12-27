using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewPractitionerLicense;

/// <summary>
///     Validates <see cref="RenewPractitionerLicenseCommand"/>.
/// </summary>
public sealed class RenewPractitionerLicenseCommandValidator : AbstractValidator<RenewPractitionerLicenseCommand>
{
    public RenewPractitionerLicenseCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();

        RuleFor(x => x.LicenseNumber)
            .NotEmpty()
            .MaximumLength(LicenseNumber.MaxLength);
    }
}