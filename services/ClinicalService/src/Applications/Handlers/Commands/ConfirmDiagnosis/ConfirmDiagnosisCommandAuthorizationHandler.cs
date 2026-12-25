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
    public override Task AuthorizeAsync(ConfirmDiagnosisCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(ConfirmDiagnosisCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
