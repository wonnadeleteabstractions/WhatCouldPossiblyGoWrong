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
    public override Task AuthorizeAsync(MarkDiagnosisAsPrimaryCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(MarkDiagnosisAsPrimaryCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
