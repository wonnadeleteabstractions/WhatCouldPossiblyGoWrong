using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.UpdateAllergyReaction;

/// <summary>
///     Validates <see cref="UpdateAllergyReactionCommand"/>.
/// </summary>
public sealed class UpdateAllergyReactionCommandValidator : AbstractValidator<UpdateAllergyReactionCommand>
{
    public UpdateAllergyReactionCommandValidator()
    {
        RuleFor(x => x.Reaction)
            .NotEmpty()
            .MaximumLength(AllergyReaction.MaxLength);
    }
}