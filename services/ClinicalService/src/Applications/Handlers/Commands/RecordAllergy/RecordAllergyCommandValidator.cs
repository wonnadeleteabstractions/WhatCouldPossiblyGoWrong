using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordAllergy;

/// <summary>
///     Validates <see cref="RecordAllergyCommand"/>.
/// </summary>
public sealed class RecordAllergyCommandValidator : AbstractValidator<RecordAllergyCommand>
{
    public RecordAllergyCommandValidator()
    {
        RuleFor(x => x.Substance)
            .NotEmpty()
            .MaximumLength(AllergySubstance.MaxLength);

        RuleFor(x => x.Reaction)
            .NotEmpty()
            .MaximumLength(AllergyReaction.MaxLength);
    }
}