using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewFacilityLicense;

/// <summary>
///     Validates <see cref="RenewFacilityLicenseCommand"/>.
/// </summary>
public sealed class RenewFacilityLicenseCommandValidator : AbstractValidator<RenewFacilityLicenseCommand>
{
    public RenewFacilityLicenseCommandValidator()
    {
        RuleFor(x => x.FacilityId)
            .NotEmpty();

        RuleFor(x => x.LicenseNumber)
            .NotEmpty()
            .MaximumLength(LicenseNumber.MaxLength);
    }
}