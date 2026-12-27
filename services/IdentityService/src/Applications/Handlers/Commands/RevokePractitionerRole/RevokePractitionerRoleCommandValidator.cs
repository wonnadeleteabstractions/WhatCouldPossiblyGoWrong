using FluentValidation;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RevokePractitionerRole;

/// <summary>
///     Validates <see cref="RevokePractitionerRoleCommand"/>.
/// </summary>
public sealed class RevokePractitionerRoleCommandValidator : AbstractValidator<RevokePractitionerRoleCommand>
{
    public RevokePractitionerRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}