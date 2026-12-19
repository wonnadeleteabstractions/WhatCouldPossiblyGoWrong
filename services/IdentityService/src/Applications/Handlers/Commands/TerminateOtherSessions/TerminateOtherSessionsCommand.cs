using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateOtherSessions;

/// <summary>
///     Command to terminate all user sessions except the current one.
/// </summary>
public sealed record TerminateOtherSessionsCommand(
    Guid UserId,
    string? CurrentSessionId) : ICommand<int>;