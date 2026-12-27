namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

/// <summary>
///     Request to change the position held in an employment.
/// </summary>
public sealed record ChangeJobTitleRequest(
    string JobTitle);