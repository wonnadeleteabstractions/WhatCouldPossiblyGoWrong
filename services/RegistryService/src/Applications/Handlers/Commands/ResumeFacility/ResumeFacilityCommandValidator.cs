using FluentValidation;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ResumeFacility;

/// <summary>
///     Validates <see cref="ResumeFacilityCommand"/>.
/// </summary>
public sealed class ResumeFacilityCommandValidator : AbstractValidator<ResumeFacilityCommand>
{
    public ResumeFacilityCommandValidator()
    {
        RuleFor(x => x.FacilityId)
            .NotEmpty();
    }
}