using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ConfirmEmailCommand;

/// <summary>
///     Command to confirm a user's email address.
/// </summary>
public sealed record ConfirmEmailCommand(string Token)
    : ICommand<UserResponse>;