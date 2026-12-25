using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ReactivateAllergy;

/// <summary>
///     Authorizes <see cref="ReactivateAllergyCommand"/>.
/// </summary>
public sealed class ReactivateAllergyCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ReactivateAllergyCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(ReactivateAllergyCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(ReactivateAllergyCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
