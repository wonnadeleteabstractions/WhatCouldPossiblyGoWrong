namespace WhatCouldPossiblyGoWrong.Shared.Common.Domain;

/// <summary>
///     Thrown when a domain invariant or business rule is violated.
/// </summary>
public class DomainException(string message): Exception(message);