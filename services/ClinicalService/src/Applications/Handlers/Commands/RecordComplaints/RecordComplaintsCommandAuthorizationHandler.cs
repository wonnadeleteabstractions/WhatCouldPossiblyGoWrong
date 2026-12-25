using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordComplaints;

/// <summary>
///     Authorizes <see cref="RecordComplaintsCommand"/>.
/// </summary>
public sealed class RecordComplaintsCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RecordComplaintsCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RecordComplaintsCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RecordComplaintsCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
