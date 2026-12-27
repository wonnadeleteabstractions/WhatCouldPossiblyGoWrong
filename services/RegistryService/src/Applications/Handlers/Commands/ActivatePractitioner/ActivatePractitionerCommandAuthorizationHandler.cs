using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ActivatePractitioner;

/// <summary>
///     Authorizes <see cref="ActivatePractitionerCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class ActivatePractitionerCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ActivatePractitionerCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(ActivatePractitionerCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(ActivatePractitionerCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}