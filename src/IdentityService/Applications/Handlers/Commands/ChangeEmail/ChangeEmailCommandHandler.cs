using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ChangeEmail;

/// <summary>
///     Handles <see cref="ChangeEmailCommand"/>.
/// </summary>
public sealed class ChangeEmailCommandHandler(
    IUserService userService,
    TimeProvider timeProvider)
    : ICommandHandler<ChangeEmailCommand, UserVerificationResponse>
{
    /// <inheritdoc />
    public async Task<UserVerificationResponse> Handle(
        ChangeEmailCommand request,
        CancellationToken cancellationToken)
    {
        return await userService.ChangeEmailAsync(
            request.UserId,
            request.NewEmail,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}