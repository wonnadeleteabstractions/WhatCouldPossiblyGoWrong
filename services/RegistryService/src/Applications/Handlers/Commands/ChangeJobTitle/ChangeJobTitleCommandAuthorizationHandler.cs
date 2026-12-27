using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeJobTitle;

/// <summary>
///     Authorizes <see cref="ChangeJobTitleCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class ChangeJobTitleCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<ChangeJobTitleCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(ChangeJobTitleCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(ChangeJobTitleCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}