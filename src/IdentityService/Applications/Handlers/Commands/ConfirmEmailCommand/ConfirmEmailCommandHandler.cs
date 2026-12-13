using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ConfirmEmailCommand;

/// <summary>
///     Handles <see cref="ConfirmEmailCommand"/>.
/// </summary>
public sealed class ConfirmEmailCommandHandler(
    IUserService userService,
    TimeProvider timeProvider)
    : ICommandHandler<ConfirmEmailCommand, UserResponse>
{
    /// <inheritdoc />
    public async Task<UserResponse> Handle(
        ConfirmEmailCommand request,
        CancellationToken cancellationToken)
    {
        return await userService.ConfirmEmailAsync(
            request.Token,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}