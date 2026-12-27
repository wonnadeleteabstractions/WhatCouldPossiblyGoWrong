using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeFacilityContacts;

/// <summary>
///     Authorizes <see cref="ChangeFacilityContactsCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class ChangeFacilityContactsCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ChangeFacilityContactsCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(ChangeFacilityContactsCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(ChangeFacilityContactsCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}