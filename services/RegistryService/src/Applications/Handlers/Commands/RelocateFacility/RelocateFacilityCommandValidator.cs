using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RelocateFacility;

/// <summary>
///     Validates <see cref="RelocateFacilityCommand"/>.
/// </summary>
public sealed class RelocateFacilityCommandValidator : AbstractValidator<RelocateFacilityCommand>
{
    public RelocateFacilityCommandValidator()
    {
        RuleFor(x => x.FacilityId)
            .NotEmpty();

        RuleFor(x => x.Address)
            .NotNull()
            .SetValidator(new AddressRequestValidator());
    }
}