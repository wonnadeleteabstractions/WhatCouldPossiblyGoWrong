using FluentValidation;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EndEmployment;

/// <summary>
///     Validates <see cref="EndEmploymentCommand"/>.
/// </summary>
public sealed class EndEmploymentCommandValidator : AbstractValidator<EndEmploymentCommand>
{
    public EndEmploymentCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();

        RuleFor(x => x.EmploymentId)
            .NotEmpty();

        RuleFor(x => x.EndsOn)
            .NotEmpty();
    }
}