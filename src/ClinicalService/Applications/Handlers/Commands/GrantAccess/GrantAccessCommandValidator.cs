using FluentValidation;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantAccess;

/// <summary>
///     Validates <see cref="GrantAccessCommand"/>.
/// </summary>
public sealed class GrantAccessCommandValidator : AbstractValidator<GrantAccessCommand>
{
    public GrantAccessCommandValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty()
            .NotEqual(x => x.PatientId)
            .WithMessage("You cannot grant access to yourself.");

        RuleFor(x => x.ExpiresAt)
            .NotEmpty();
    }
}