using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RegisterUser;

/// <summary>
///     Handles <see cref="RegisterUserCommand"/>.
/// </summary>
public sealed class RegisterUserCommandHandler(
    IUserService userService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider)
    : ICommandHandler<RegisterUserCommand, UserResponse>
{
    /// <inheritdoc />
    public async Task<UserResponse> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var currentTime = timeProvider.GetUtcNow();

        var registration = await userService.RegisterAsync(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.Sex,
            request.BirthDate,
            currentTime,
            UserRole.Patient,
            request.IsSubscribedToNotifications,
            cancellationToken);

        var user = registration.User;

        await eventPublisher.PublishAsync(
               new UserRegisteredEvent(
                   user.Id,
                   user.Email,
                   user.FirstName,
                   user.LastName,
                   currentTime),
               cancellationToken);

        await eventPublisher.PublishAsync(
            new EmailConfirmationRequestedEvent(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                registration.VerificationLink,
                registration.VerificationLinkExpiresAt,
                currentTime),
            cancellationToken);

        return user;
    }
}