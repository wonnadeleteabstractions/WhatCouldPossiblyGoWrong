namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

/// <summary>
///     Request to change the current user's email address.
/// </summary>
public sealed record ChangeEmailRequest(string NewEmail);
