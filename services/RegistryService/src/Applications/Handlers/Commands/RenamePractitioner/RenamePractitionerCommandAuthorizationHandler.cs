using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenamePractitioner;

/// <summary>
///     Authorizes <see cref="RenamePractitionerCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RenamePractitionerCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RenamePractitionerCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RenamePractitionerCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RenamePractitionerCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}