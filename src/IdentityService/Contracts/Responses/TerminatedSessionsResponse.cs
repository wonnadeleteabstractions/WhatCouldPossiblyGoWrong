namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;

/// <summary>
///     Represents the number of terminated user sessions.
/// </summary>
public sealed record TerminatedSessionsResponse(int Count);
