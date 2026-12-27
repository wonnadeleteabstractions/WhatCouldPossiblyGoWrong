using FluentValidation;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.AssignPractitionerRole;

/// <summary>
///     Validates <see cref="AssignPractitionerRoleCommand"/>.
/// </summary>
public sealed class AssignPractitionerRoleCommandValidator : AbstractValidator<AssignPractitionerRoleCommand>
{
    public AssignPractitionerRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Role)
            .Must(role => PractitionerRoles.Contains(role))
            .WithMessage("Role must be Doctor, Nurse or Pharmacist.");
    }
}