using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkDiagnosisAsPrimary;

/// <summary>
///     Authorizes <see cref="MarkDiagnosisAsPrimaryCommand"/>.
/// </summary>
public sealed class MarkDiagnosisAsPrimaryCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<MarkDiagnosisAsPrimaryCommand>(currentUser)
{
    /// <inheritdoc />
    protected override IReadOnlyCollection<UserRole> AllowedRoles { get; } = [UserRole.Doctor];
}
