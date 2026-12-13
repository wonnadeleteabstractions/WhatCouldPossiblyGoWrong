using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.TerminateSession;

/// <summary>
///     Command to terminate a specific user session.
/// </summary>
public sealed record TerminateSessionCommand(
    Guid UserId,
    string SessionId) : ICommand;