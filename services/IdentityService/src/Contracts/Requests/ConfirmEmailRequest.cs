namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

/// <summary>
///     Request to confirm a user's email address.
/// </summary>
public sealed record ConfirmEmailRequest(string Token);
