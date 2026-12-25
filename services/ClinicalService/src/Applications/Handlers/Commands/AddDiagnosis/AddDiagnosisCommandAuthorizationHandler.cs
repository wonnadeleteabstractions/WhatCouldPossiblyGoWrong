using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.AddDiagnosis;

/// <summary>
///     Authorizes <see cref="AddDiagnosisCommand"/>.
/// </summary>
public sealed class AddDiagnosisCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<AddDiagnosisCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(AddDiagnosisCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(AddDiagnosisCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
