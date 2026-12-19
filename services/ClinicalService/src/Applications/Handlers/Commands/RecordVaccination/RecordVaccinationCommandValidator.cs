using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVaccination;

/// <summary>
///     Validates <see cref="RecordVaccinationCommand"/>.
/// </summary>
public sealed class RecordVaccinationCommandValidator : AbstractValidator<RecordVaccinationCommand>
{
    public RecordVaccinationCommandValidator()
    {
        RuleFor(x => x.Vaccine)
            .NotEmpty()
            .MaximumLength(VaccineName.MaxLength);

        RuleFor(x => x.Dose)
            .InclusiveBetween(VaccineDose.MinValue, VaccineDose.MaxValue);

        RuleFor(x => x.AdministeredAt)
            .NotEmpty();
    }
}