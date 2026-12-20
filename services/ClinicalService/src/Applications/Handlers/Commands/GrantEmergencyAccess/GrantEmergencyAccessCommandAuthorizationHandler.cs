using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantEmergencyAccess;

/// <summary>
///     Authorizes <see cref="GrantEmergencyAccessCommand"/>.
/// </summary>
public sealed class GrantEmergencyAccessCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<GrantEmergencyAccessCommand>(currentUser)
{
    /// <inheritdoc />
    protected override IReadOnlyCollection<UserRole> AllowedRoles { get; } = [UserRole.Doctor];
}
