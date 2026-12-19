using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordNotes;

/// <summary>
///     Validates <see cref="RecordNotesCommand"/>.
/// </summary>
public sealed class RecordNotesCommandValidator : AbstractValidator<RecordNotesCommand>
{
    public RecordNotesCommandValidator()
    {
        RuleFor(x => x.Value)
            .MaximumLength(ClinicalNotes.MaxLength);
    }
}