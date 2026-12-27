using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewPractitionerLicense;

/// <summary>
///     Authorizes <see cref="RenewPractitionerLicenseCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RenewPractitionerLicenseCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RenewPractitionerLicenseCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RenewPractitionerLicenseCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RenewPractitionerLicenseCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}