using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.SetBloodType;

/// <summary>
///     Validates <see cref="SetBloodTypeCommand"/>.
/// </summary>
public sealed class SetBloodTypeCommandValidator : AbstractValidator<SetBloodTypeCommand>
{
    public SetBloodTypeCommandValidator()
    {
        RuleFor(x => x.BloodType)
            .NotEmpty()
            .IsEnumName(typeof(BloodType), caseSensitive: false);
    }
}