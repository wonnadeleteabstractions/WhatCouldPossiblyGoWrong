using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.AddDiagnosis;

/// <summary>
///     Validates <see cref="AddDiagnosisCommand"/>.
/// </summary>
public sealed class AddDiagnosisCommandValidator : AbstractValidator<AddDiagnosisCommand>
{
    public AddDiagnosisCommandValidator()
    {
        RuleFor(x => x.Icd10Code)
            .NotEmpty()
            .MaximumLength(Icd10Code.MaxLength);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(DiagnosisName.MaxLength);

        RuleFor(x => x.Certainty)
            .NotEmpty()
            .IsEnumName(typeof(DiagnosisCertainty), caseSensitive: false);
    }
}