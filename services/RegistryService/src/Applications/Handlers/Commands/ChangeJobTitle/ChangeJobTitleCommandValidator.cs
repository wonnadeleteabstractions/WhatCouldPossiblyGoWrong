using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeJobTitle;

/// <summary>
///     Validates <see cref="ChangeJobTitleCommand"/>.
/// </summary>
public sealed class ChangeJobTitleCommandValidator : AbstractValidator<ChangeJobTitleCommand>
{
    public ChangeJobTitleCommandValidator()
    {
        RuleFor(x => x.PractitionerId)
            .NotEmpty();

        RuleFor(x => x.EmploymentId)
            .NotEmpty();

        RuleFor(x => x.JobTitle)
            .NotEmpty()
            .MaximumLength(JobTitle.MaxLength);
    }
}