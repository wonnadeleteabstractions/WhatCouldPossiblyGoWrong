using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.DeactivatePractitioner;

/// <summary>
///     Authorizes <see cref="DeactivatePractitionerCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class DeactivatePractitionerCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<DeactivatePractitionerCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(DeactivatePractitionerCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(DeactivatePractitionerCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}