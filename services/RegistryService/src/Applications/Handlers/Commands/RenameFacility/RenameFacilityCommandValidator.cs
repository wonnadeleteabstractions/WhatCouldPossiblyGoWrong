using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenameFacility;

/// <summary>
///     Validates <see cref="RenameFacilityCommand"/>.
/// </summary>
public sealed class RenameFacilityCommandValidator : AbstractValidator<RenameFacilityCommand>
{
    public RenameFacilityCommandValidator()
    {
        RuleFor(x => x.FacilityId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(FacilityName.MaxLength);
    }
}