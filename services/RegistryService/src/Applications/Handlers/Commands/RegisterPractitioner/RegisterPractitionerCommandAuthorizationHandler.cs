using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterPractitioner;

/// <summary>
///     Authorizes <see cref="RegisterPractitionerCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class RegisterPractitionerCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RegisterPractitionerCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RegisterPractitionerCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RegisterPractitionerCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}