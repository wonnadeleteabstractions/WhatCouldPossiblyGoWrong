using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.RegistryService.Domain.Exceptions;

/// <summary>
///     Thrown when a registry domain invariant or business rule is violated.
/// </summary>
public sealed class RegistryException(string message)
    : DomainException(message);