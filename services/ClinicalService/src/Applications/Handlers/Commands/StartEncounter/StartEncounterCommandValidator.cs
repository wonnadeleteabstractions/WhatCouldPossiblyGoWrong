using FluentValidation;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.StartEncounter;

/// <summary>
///     Validates <see cref="StartEncounterCommand"/>.
/// </summary>
public sealed class StartEncounterCommandValidator : AbstractValidator<StartEncounterCommand>
{
    public StartEncounterCommandValidator()
    {
        RuleFor(x => x.PatientId)
            .NotEmpty();

        RuleFor(x => x.FacilityId)
            .NotEmpty();

        RuleFor(x => x.ReferralId)
            .NotEmpty();
    }
}