using FluentValidation;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.CloseFacility;

/// <summary>
///     Validates <see cref="CloseFacilityCommand"/>.
/// </summary>
public sealed class CloseFacilityCommandValidator : AbstractValidator<CloseFacilityCommand>
{
    public CloseFacilityCommandValidator()
    {
        RuleFor(x => x.FacilityId)
            .NotEmpty();
    }
}