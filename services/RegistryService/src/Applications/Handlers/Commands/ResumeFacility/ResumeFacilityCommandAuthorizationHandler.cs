using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ResumeFacility;

/// <summary>
///     Authorizes <see cref="ResumeFacilityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class ResumeFacilityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ResumeFacilityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(ResumeFacilityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(ResumeFacilityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}