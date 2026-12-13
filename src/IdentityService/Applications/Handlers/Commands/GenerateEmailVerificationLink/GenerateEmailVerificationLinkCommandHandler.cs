using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.GenerateEmailVerificationLink;

/// <summary>
///     Handles <see cref="GenerateEmailVerificationLinkCommand"/>.
/// </summary>
public sealed class GenerateEmailVerificationLinkCommandHandler(
    IUserService userService,
    TimeProvider timeProvider)
    : ICommandHandler<GenerateEmailVerificationLinkCommand, EmailVerificationResponse>
{
    /// <inheritdoc />
    public async Task<EmailVerificationResponse> Handle(
        GenerateEmailVerificationLinkCommand request,
        CancellationToken cancellationToken)
    {
        return await userService.GenerateEmailVerificationLinkAsync(
            request.UserId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}