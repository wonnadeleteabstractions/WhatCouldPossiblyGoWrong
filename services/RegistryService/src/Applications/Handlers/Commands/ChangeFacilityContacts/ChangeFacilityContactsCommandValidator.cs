using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeFacilityContacts;

/// <summary>
///     Validates <see cref="ChangeFacilityContactsCommand"/>.
/// </summary>
public sealed class ChangeFacilityContactsCommandValidator : AbstractValidator<ChangeFacilityContactsCommand>
{
    public ChangeFacilityContactsCommandValidator()
    {
        RuleFor(x => x.FacilityId)
            .NotEmpty();

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MaximumLength(RegistryLimits.MaxRawPhoneNumberLength);

        RuleFor(x => x.Email)
            .MaximumLength(Email.MaxLength);
    }
}