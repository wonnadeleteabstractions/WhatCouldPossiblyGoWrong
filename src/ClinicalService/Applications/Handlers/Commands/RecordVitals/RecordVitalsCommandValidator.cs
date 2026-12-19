using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVitals;

/// <summary>
///     Validates <see cref="RecordVitalsCommand"/>.
/// </summary>
public sealed class RecordVitalsCommandValidator : AbstractValidator<RecordVitalsCommand>
{
    public RecordVitalsCommandValidator()
    {
        RuleFor(x => x.Value)
            .MaximumLength(VitalSigns.MaxLength);
    }
}