using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterFacility;

/// <summary>
///     Authorizes <see cref="RegisterFacilityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RegisterFacilityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RegisterFacilityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RegisterFacilityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RegisterFacilityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}