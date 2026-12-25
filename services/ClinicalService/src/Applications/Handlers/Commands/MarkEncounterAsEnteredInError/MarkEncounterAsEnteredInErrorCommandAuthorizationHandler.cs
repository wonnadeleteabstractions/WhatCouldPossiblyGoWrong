using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkEncounterAsEnteredInError;

/// <summary>
///     Authorizes <see cref="MarkEncounterAsEnteredInErrorCommand"/>.
/// </summary>
public sealed class MarkEncounterAsEnteredInErrorCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<MarkEncounterAsEnteredInErrorCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(MarkEncounterAsEnteredInErrorCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(MarkEncounterAsEnteredInErrorCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
