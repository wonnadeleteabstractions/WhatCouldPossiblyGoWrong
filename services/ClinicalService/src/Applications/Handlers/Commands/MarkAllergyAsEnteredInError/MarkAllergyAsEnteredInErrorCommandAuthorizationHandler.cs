using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkAllergyAsEnteredInError;

/// <summary>
///     Authorizes <see cref="MarkAllergyAsEnteredInErrorCommand"/>.
/// </summary>
public sealed class MarkAllergyAsEnteredInErrorCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<MarkAllergyAsEnteredInErrorCommand>(currentUser)
{
    /// <inheritdoc />
    protected override IReadOnlyCollection<UserRole> AllowedRoles { get; } = [UserRole.Doctor];
}
