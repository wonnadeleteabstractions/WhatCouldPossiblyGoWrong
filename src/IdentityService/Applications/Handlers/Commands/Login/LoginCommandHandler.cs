using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.Login;

/// <summary>
///     Handles <see cref="LoginCommand"/>.
/// </summary>
public sealed class LoginCommandHandler(
    IUserService userService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider)
    : ICommandHandler<LoginCommand, TokensPairResponse>
{
    /// <inheritdoc />
    public async Task<TokensPairResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var currentTime = timeProvider.GetUtcNow();

        var response = await userService.LoginAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (response.User is { } user)
        {
            await eventPublisher.PublishAsync(
                new UserLoggedInEvent(
                    user.Id,
                    user.Email,
                    user.FirstName,
                    user.LastName,
                    request.UserIp,
                    request.UserAgent,
                    currentTime),
                cancellationToken);
        }

        return response.Tokens;
    }
}