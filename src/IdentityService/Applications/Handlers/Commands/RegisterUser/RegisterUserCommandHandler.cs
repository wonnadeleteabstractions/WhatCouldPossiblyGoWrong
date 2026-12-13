using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RegisterUser;

/// <summary>
///     Handles <see cref="RegisterUserCommand"/>.
/// </summary>
public sealed class RegisterUserCommandHandler(
    IUserService userService,
    TimeProvider timeProvider)
    : ICommandHandler<RegisterUserCommand, UserVerificationResponse>
{
    /// <inheritdoc />
    public async Task<UserVerificationResponse> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        return await userService.RegisterAsync(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.Sex,
            request.BirthDate,
            timeProvider.GetUtcNow(),
            UserRole.Client,
            request.IsSubscribedToNotifications,
            cancellationToken);
    }
}