using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.NameCase;

/// <summary>
///     Validates <see cref="NameCaseCommand"/>.
/// </summary>
public sealed class NameCaseCommandValidator : AbstractValidator<NameCaseCommand>
{
    public NameCaseCommandValidator()
    {
        RuleFor(x => x.Value)
            .MaximumLength(CaseName.MaxLength);
    }
}