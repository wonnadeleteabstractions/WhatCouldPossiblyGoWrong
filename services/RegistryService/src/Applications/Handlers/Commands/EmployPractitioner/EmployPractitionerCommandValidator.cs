using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EmployPractitioner;

/// <summary>
///     Validates <see cref="EmployPractitionerCommand"/>.
/// </summary>
public sealed class EmployPractitionerCommandValidator : AbstractValidator<EmployPractitionerCommand>
{
    public EmployPractitionerCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();

        RuleFor(x => x.FacilityId)
            .NotEmpty();

        RuleFor(x => x.JobTitle)
            .NotEmpty()
            .MaximumLength(JobTitle.MaxLength);

        RuleFor(x => x.StartsOn)
            .NotEmpty();
    }
}