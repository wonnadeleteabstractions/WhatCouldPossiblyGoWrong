using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.NameCase;

/// <summary>
///     Authorizes <see cref="NameCaseCommand"/>.
/// </summary>
public sealed class NameCaseCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<NameCaseCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(NameCaseCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(NameCaseCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
