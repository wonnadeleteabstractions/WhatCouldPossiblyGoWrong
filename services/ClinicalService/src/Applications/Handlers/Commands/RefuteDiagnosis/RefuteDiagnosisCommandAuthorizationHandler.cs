using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RefuteDiagnosis;

/// <summary>
///     Authorizes <see cref="RefuteDiagnosisCommand"/>.
/// </summary>
public sealed class RefuteDiagnosisCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RefuteDiagnosisCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RefuteDiagnosisCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RefuteDiagnosisCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
