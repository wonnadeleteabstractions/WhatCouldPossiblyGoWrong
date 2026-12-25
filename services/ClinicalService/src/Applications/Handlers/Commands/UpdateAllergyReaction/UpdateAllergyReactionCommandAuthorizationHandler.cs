using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.UpdateAllergyReaction;

/// <summary>
///     Authorizes <see cref="UpdateAllergyReactionCommand"/>.
/// </summary>
public sealed class UpdateAllergyReactionCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<UpdateAllergyReactionCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(UpdateAllergyReactionCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(UpdateAllergyReactionCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
