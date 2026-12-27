using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;

/// <summary>
///     Validates <see cref="AddressRequest"/>.
/// </summary>
public sealed class AddressRequestValidator : AbstractValidator<AddressRequest>
{
    public AddressRequestValidator()
    {
        RuleFor(x => x.Region)
            .NotEmpty()
            .MaximumLength(Address.MaxRegionLength);

        RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(Address.MaxCityLength);

        RuleFor(x => x.Street)
            .NotEmpty()
            .MaximumLength(Address.MaxStreetLength);

        RuleFor(x => x.Building)
            .NotEmpty()
            .MaximumLength(Address.MaxBuildingLength);

        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .Length(Address.MinPostalCodeLength, Address.MaxPostalCodeLength);

        RuleFor(x => x.Room)
            .MaximumLength(Address.MaxRoomLength);
    }
}