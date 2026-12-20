using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ReactivateAllergy;

/// <summary>
///     Authorizes <see cref="ReactivateAllergyCommand"/>.
/// </summary>
public sealed class ReactivateAllergyCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ReactivateAllergyCommand>(currentUser)
{
    /// <inheritdoc />
    protected override IReadOnlyCollection<UserRole> AllowedRoles { get; } = [UserRole.Doctor];
}
