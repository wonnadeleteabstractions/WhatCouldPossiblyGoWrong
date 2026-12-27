using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.AssignPractitionerRole;

/// <summary>
///     Handles <see cref="AssignPractitionerRoleCommand"/>. Only patients and practitioners are changed:
///     staff and administrator roles are never replaced by a registry profession.
/// </summary>
public sealed class AssignPractitionerRoleCommandHandler(
    IUserService userService,
    ILogger<AssignPractitionerRoleCommandHandler> logger) : ICommandHandler<AssignPractitionerRoleCommand, UserResponse>
{
    /// <inheritdoc />
    public async Task<UserResponse> Handle(
        AssignPractitionerRoleCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(request.UserId, cancellationToken);

        if (user.Role != nameof(UserRole.Patient) && !PractitionerRoles.Contains(user.Role))
        {
            logger.LogWarning(
                "User {UserId} keeps role {Role} instead of practitioner role {PractitionerRole}",
                request.UserId, user.Role, request.Role);

            return user;
        }

        return await userService.ChangeRoleAsync(request.UserId, request.Role, cancellationToken);
    }
}