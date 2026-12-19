using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordComplaints;

/// <summary>
///     Validates <see cref="RecordComplaintsCommand"/>.
/// </summary>
public sealed class RecordComplaintsCommandValidator : AbstractValidator<RecordComplaintsCommand>
{
    public RecordComplaintsCommandValidator()
    {
        RuleFor(x => x.Value)
            .MaximumLength(Complaints.MaxLength);
    }
}