using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.FinishEncounter;

/// <summary>
///     Authorizes <see cref="FinishEncounterCommand"/>.
/// </summary>
public sealed class FinishEncounterCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<FinishEncounterCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(FinishEncounterCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(FinishEncounterCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
