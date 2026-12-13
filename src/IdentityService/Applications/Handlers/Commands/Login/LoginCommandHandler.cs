using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.Login;

/// <summary>
///     Handles <see cref="LoginCommand"/>.
/// </summary>
public sealed class LoginCommandHandler(
    IUserService userService,
    TimeProvider timeProvider)
    : ICommandHandler<LoginCommand, AuthResponse>
{
    /// <inheritdoc />
    public async Task<AuthResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var response =  await userService.LoginAsync(
            request.Email,
            request.Password,
            request.OtpCode,
            cancellationToken);

        return response;
    }
}