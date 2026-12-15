using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.GenerateEmailVerificationLink;

/// <summary>
///     Handles <see cref="GenerateEmailVerificationLinkCommand"/>.
/// </summary>
public sealed class GenerateEmailVerificationLinkCommandHandler(
    IUserService userService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider)
    : ICommandHandler<GenerateEmailVerificationLinkCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        GenerateEmailVerificationLinkCommand request,
        CancellationToken cancellationToken)
    {
        var currentTime = timeProvider.GetUtcNow();

        var verification = await userService.GenerateEmailVerificationLinkAsync(
            request.UserId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        await eventPublisher.PublishAsync(
            new EmailConfirmationRequestedEvent(
                verification.UserId,
                verification.Email,
                verification.FirstName,
                verification.LastName,
                verification.VerificationLink,
                verification.ExpiresAt,
                currentTime),
            cancellationToken);
    }
}