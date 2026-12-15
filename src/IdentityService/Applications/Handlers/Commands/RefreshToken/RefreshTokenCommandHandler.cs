using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RefreshToken;

/// <summary>
///     Handles <see cref="RefreshTokenCommand"/>.
/// </summary>
public sealed class RefreshTokenCommandHandler(
    IUserService userService)
    : ICommandHandler<RefreshTokenCommand, TokensPairResponse>
{
    /// <inheritdoc />
    public async Task<TokensPairResponse> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        return await userService.RefreshTokenAsync(
            request.RefreshToken,
            cancellationToken);
    }
}
