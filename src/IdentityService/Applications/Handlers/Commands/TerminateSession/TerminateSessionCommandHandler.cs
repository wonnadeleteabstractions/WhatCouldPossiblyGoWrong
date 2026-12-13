using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateSession;

/// <summary>
///     Handles <see cref="TerminateSessionCommand"/>.
/// </summary>
public sealed class TerminateSessionCommandHandler(
    IUserService userService)
    : ICommandHandler<TerminateSessionCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        TerminateSessionCommand request,
        CancellationToken cancellationToken)
    {
        await userService.TerminateSessionAsync(
            request.UserId,
            request.SessionId,
            cancellationToken);
    }
}