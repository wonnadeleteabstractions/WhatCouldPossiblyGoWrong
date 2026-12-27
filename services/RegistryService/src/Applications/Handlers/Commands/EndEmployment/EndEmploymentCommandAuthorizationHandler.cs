using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EndEmployment;

/// <summary>
///     Authorizes <see cref="EndEmploymentCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class EndEmploymentCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<EndEmploymentCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(EndEmploymentCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(EndEmploymentCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}