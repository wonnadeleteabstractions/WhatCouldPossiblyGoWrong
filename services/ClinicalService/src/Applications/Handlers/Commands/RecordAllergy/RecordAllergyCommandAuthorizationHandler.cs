using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordAllergy;

/// <summary>
///     Authorizes <see cref="RecordAllergyCommand"/>.
/// </summary>
public sealed class RecordAllergyCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RecordAllergyCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RecordAllergyCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RecordAllergyCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
