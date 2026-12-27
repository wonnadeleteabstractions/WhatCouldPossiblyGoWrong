using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.SuspendFacility;

/// <summary>
///     Authorizes <see cref="SuspendFacilityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class SuspendFacilityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<SuspendFacilityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(SuspendFacilityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(SuspendFacilityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}