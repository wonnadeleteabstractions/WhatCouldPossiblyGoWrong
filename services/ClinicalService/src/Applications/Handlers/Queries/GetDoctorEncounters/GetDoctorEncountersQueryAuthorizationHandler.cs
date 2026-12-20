using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetDoctorEncounters;

/// <summary>
///     Authorizes <see cref="GetDoctorEncountersQuery"/>.
/// </summary>
public sealed class GetDoctorEncountersQueryAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<GetDoctorEncountersQuery>(currentUser)
{
    /// <inheritdoc />
    protected override IReadOnlyCollection<UserRole> AllowedRoles { get; } = [UserRole.Doctor];
}
