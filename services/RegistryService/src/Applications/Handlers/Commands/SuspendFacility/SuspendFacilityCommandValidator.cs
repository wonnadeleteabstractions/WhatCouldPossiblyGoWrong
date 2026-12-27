using FluentValidation;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.SuspendFacility;

/// <summary>
///     Validates <see cref="SuspendFacilityCommand"/>.
/// </summary>
public sealed class SuspendFacilityCommandValidator : AbstractValidator<SuspendFacilityCommand>
{
    public SuspendFacilityCommandValidator()
    {
        RuleFor(x => x.FacilityId)
            .NotEmpty();
    }
}