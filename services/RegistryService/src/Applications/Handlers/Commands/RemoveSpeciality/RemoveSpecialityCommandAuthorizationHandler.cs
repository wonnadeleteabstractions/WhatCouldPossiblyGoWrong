using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RemoveSpeciality;

/// <summary>
///     Authorizes <see cref="RemoveSpecialityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RemoveSpecialityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RemoveSpecialityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RemoveSpecialityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RemoveSpecialityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}