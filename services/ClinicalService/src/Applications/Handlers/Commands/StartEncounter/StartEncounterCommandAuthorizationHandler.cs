using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.StartEncounter;

/// <summary>
///     Authorizes <see cref="StartEncounterCommand"/>.
/// </summary>
public sealed class StartEncounterCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<StartEncounterCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(StartEncounterCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(StartEncounterCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
