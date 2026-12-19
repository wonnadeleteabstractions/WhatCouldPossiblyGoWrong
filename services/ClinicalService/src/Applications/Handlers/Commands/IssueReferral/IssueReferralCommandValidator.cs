using FluentValidation;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.IssueReferral;

/// <summary>
///     Validates <see cref="IssueReferralCommand"/>.
/// </summary>
public sealed class IssueReferralCommandValidator : AbstractValidator<IssueReferralCommand>
{
    public IssueReferralCommandValidator()
    {
        RuleFor(x => x.Speciality)
            .NotEmpty()
            .MaximumLength(Speciality.MaxLength);

        RuleFor(x => x.Reason)
            .NotEmpty()
            .MaximumLength(ReferralReason.MaxLength);

        RuleFor(x => x.ValidUntil)
            .NotEmpty();
    }
}