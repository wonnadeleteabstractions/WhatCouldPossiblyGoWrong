using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkVaccinationAsEnteredInError;

/// <summary>
///     Authorizes <see cref="MarkVaccinationAsEnteredInErrorCommand"/>.
/// </summary>
public sealed class MarkVaccinationAsEnteredInErrorCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<MarkVaccinationAsEnteredInErrorCommand>(currentUser)
{
    /// <inheritdoc />
    protected override IReadOnlyCollection<UserRole> AllowedRoles { get; } = [UserRole.Doctor, UserRole.Nurse];
}
