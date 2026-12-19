using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantEmergencyAccess;

/// <summary>
///     Validates <see cref="GrantEmergencyAccessCommand"/>.
/// </summary>
public sealed class GrantEmergencyAccessCommandValidator : AbstractValidator<GrantEmergencyAccessCommand>
{
    public GrantEmergencyAccessCommandValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty()
            .MaximumLength(AccessGrantReason.MaxLength);
    }
}