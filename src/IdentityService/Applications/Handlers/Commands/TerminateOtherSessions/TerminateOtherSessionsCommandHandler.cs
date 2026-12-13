using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateOtherSessions;

/// <summary>
///     Handles <see cref="TerminateOtherSessionsCommand"/>.
/// </summary>
public sealed class TerminateOtherSessionsCommandHandler(
    IUserService userService)
    : ICommandHandler<TerminateOtherSessionsCommand, int>
{
    /// <inheritdoc />
    public async Task<int> Handle(
        TerminateOtherSessionsCommand request,
        CancellationToken cancellationToken)
    {
        return await userService.TerminateOtherSessionsAsync(
            request.UserId,
            request.CurrentSessionId,
            cancellationToken);
    }
}