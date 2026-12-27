using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RelocateFacility;

/// <summary>
///     Authorizes <see cref="RelocateFacilityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RelocateFacilityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RelocateFacilityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RelocateFacilityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RelocateFacilityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}