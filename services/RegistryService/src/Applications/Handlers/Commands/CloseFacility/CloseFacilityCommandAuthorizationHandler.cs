using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.CloseFacility;

/// <summary>
///     Authorizes <see cref="CloseFacilityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class CloseFacilityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<CloseFacilityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(CloseFacilityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(CloseFacilityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}