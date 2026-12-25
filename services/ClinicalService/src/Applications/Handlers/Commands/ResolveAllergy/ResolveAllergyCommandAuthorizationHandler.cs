using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ResolveAllergy;

/// <summary>
///     Authorizes <see cref="ResolveAllergyCommand"/>.
/// </summary>
public sealed class ResolveAllergyCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ResolveAllergyCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(ResolveAllergyCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(ResolveAllergyCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
