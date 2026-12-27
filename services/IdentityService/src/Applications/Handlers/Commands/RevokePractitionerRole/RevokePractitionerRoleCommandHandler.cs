using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RevokePractitionerRole;

/// <summary>
///     Handles <see cref="RevokePractitionerRoleCommand"/>. Only a practitioner role is taken away.
/// </summary>
public sealed class RevokePractitionerRoleCommandHandler(
    IUserService userService) : ICommandHandler<RevokePractitionerRoleCommand, UserResponse>
{
    /// <inheritdoc />
    public async Task<UserResponse> Handle(
        RevokePractitionerRoleCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(request.UserId, cancellationToken);

        if (!PractitionerRoles.Contains(user.Role))
        {
            return user;
        }

        return await userService.ChangeRoleAsync(request.UserId, UserRole.Patient, cancellationToken);
    }
}