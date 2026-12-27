using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewFacilityLicense;

/// <summary>
///     Authorizes <see cref="RenewFacilityLicenseCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RenewFacilityLicenseCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RenewFacilityLicenseCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RenewFacilityLicenseCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RenewFacilityLicenseCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}