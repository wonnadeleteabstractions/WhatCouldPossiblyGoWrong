using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordNotes;

/// <summary>
///     Authorizes <see cref="RecordNotesCommand"/>.
/// </summary>
public sealed class RecordNotesCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RecordNotesCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RecordNotesCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RecordNotesCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
