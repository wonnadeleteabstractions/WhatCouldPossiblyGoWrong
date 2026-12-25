using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVitals;

/// <summary>
///     Authorizes <see cref="RecordVitalsCommand"/>.
/// </summary>
public sealed class RecordVitalsCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RecordVitalsCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RecordVitalsCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RecordVitalsCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
