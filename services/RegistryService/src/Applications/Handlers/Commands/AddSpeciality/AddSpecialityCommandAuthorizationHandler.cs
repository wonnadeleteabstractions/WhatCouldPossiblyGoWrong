using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.AddSpeciality;

/// <summary>
///     Authorizes <see cref="AddSpecialityCommand"/>. Only platform administrators maintain the registry.
/// </summary>
public sealed class AddSpecialityCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<AddSpecialityCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(AddSpecialityCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(AddSpecialityCommand), UserRoleTypes.PlatformAdministrator);
        return Task.CompletedTask;
    }
}