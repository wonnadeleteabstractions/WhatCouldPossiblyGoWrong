using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.Login;

/// <summary>
///     Command to authenticate a user.
/// </summary>
public sealed record LoginCommand(
    string Email,
    string Password,
    string? UserIp,
    string? UserAgent) : ICommand<TokensPairResponse>;