using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EmployPractitioner;

/// <summary>
///     Authorizes <see cref="EmployPractitionerCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class EmployPractitionerCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<EmployPractitionerCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(EmployPractitionerCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(EmployPractitionerCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}