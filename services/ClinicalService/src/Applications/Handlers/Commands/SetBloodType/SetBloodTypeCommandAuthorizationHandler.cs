using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.SetBloodType;

/// <summary>
///     Authorizes <see cref="SetBloodTypeCommand"/>.
/// </summary>
public sealed class SetBloodTypeCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<SetBloodTypeCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(SetBloodTypeCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(SetBloodTypeCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
