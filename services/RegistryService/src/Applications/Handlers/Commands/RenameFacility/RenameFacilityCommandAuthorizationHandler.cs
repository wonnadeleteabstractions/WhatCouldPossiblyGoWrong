using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenameFacility;

/// <summary>
///     Authorizes <see cref="RenameFacilityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RenameFacilityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RenameFacilityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RenameFacilityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RenameFacilityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}