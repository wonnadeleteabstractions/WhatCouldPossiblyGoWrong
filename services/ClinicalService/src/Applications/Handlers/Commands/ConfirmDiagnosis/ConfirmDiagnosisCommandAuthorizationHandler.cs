using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ConfirmDiagnosis;

/// <summary>
///     Authorizes <see cref="ConfirmDiagnosisCommand"/>.
/// </summary>
public sealed class ConfirmDiagnosisCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ConfirmDiagnosisCommand>(currentUser)
{
    /// <inheritdoc />
    protected override IReadOnlyCollection<UserRole> AllowedRoles { get; } = [UserRole.Doctor];
}
