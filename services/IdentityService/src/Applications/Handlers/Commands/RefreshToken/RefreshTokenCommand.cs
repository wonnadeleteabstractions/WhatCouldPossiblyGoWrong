using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RefreshToken;

/// <summary>
///     Command to renew the access and refresh tokens of a user.
/// </summary>
public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<TokensPairResponse>;
